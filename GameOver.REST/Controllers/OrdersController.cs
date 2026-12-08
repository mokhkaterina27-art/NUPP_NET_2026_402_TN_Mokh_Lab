using System.ComponentModel.DataAnnotations;
using GameOver.Common.Interfaces;
using GameOver.Common.Models;
using GameOver.Infrastructure.Identity;
using GameOver.Infrastructure.Models;
using GameOver.REST.Extensions;
using GameOver.REST.Mapping;
using GameOver.REST.Models;
using GameOver.REST.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameOver.REST.Controllers;

[ApiController]
[Route("api/orders")]
[Produces("application/json")]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status403Forbidden)]
public class OrdersController : ControllerBase
{
    private readonly ICrudServiceAsync<OrderModel> _orders;
    private readonly ICrudServiceAsync<CustomerModel> _customers;
    private readonly ICrudServiceAsync<ProductModel> _products;
    private readonly CurrentUserService _currentUser;

    public OrdersController(
        ICrudServiceAsync<OrderModel> orders,
        ICrudServiceAsync<CustomerModel> customers,
        ICrudServiceAsync<ProductModel> products,
        CurrentUserService currentUser)
    {
        _orders = orders;
        _customers = customers;
        _products = products;
        _currentUser = currentUser;
    }

    [HttpGet]
    [Authorize(Roles = AppRoles.Staff)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResponse<OrderResponse>>> GetAll(
        [FromQuery, Range(1, int.MaxValue)] int page = 1,
        [FromQuery, Range(1, 100)] int pageSize = 10)
    {
        var orders = await _orders.ReadAllAsync(page, pageSize);

        return Ok(new PagedResponse<OrderResponse>
        {
            Page = page,
            PageSize = pageSize,
            Items = orders.Select(o => o.ToResponse()).ToList()
        });
    }

    [HttpGet("my")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IEnumerable<OrderResponse>>> GetMy()
    {
        var customer = await _currentUser.GetCustomerAsync(User);
        if (customer is null)
        {
            return NotFound();
        }

        var orders = await _orders.ReadAllAsync();
        return Ok(orders
            .Where(o => o.CustomerId == customer.Id)
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => o.ToResponse())
            .ToList());
    }

    [HttpGet("{id:guid}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderResponse>> GetById(Guid id)
    {
        var order = await _orders.FindAsync(id);
        if (order is null)
        {
            return NotFound();
        }

        if (!await CanAccessAsync(order))
        {
            return Forbid();
        }

        return Ok(order.ToResponse());
    }

    [HttpPost]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<OrderResponse>> Create(OrderCreateRequest request)
    {
        CustomerModel? customer;
        if (CurrentUserService.IsStaff(User))
        {
            if (request.CustomerId is not Guid customerId)
            {
                ModelState.AddModelError(nameof(request.CustomerId), "Менеджер або адміністратор має вказати customerId.");
                return ValidationProblem(ModelState);
            }

            customer = await _customers.FindAsync(customerId);
            if (customer is null)
            {
                ModelState.AddModelError(nameof(request.CustomerId), "Покупця з таким Id не знайдено.");
                return ValidationProblem(ModelState);
            }
        }
        else
        {
            customer = await _currentUser.GetCustomerAsync(User);
            if (customer is null)
            {
                return Problem(
                    statusCode: StatusCodes.Status403Forbidden,
                    title: "Профіль покупця не знайдено",
                    detail: "Обліковий запис не пов'язаний з профілем покупця.");
            }
        }

        var order = new OrderModel
        {
            PublicId = Guid.NewGuid(),
            CustomerId = customer.Id,
            Status = OrderStatus.New,
            CreatedAt = DateTime.Now
        };

        var reserved = new List<ProductModel>();
        foreach (var group in request.Items.GroupBy(i => i.ProductId))
        {
            int quantity = group.Sum(i => i.Quantity);
            var product = await _products.FindAsync(group.Key);

            if (product is null)
            {
                ModelState.AddModelError(nameof(request.Items), $"Товар {group.Key} не знайдено.");
                continue;
            }

            if (product.StockQuantity < quantity)
            {
                ModelState.AddModelError(nameof(request.Items),
                    $"Товару «{product.Title}» недостатньо на складі (залишок: {product.StockQuantity}).");
                continue;
            }

            product.StockQuantity -= quantity;
            reserved.Add(product);
            order.Items.Add(new OrderItemModel
            {
                ProductId = product.Id,
                Quantity = quantity,
                UnitPrice = product.Price
            });
        }

        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        order.TotalAmount = order.Items.Sum(i => i.UnitPrice * i.Quantity);
        await _orders.CreateAsync(order);

        foreach (var product in reserved)
        {
            await _products.UpdateAsync(product);
        }

        var created = await _orders.ReadAsync(order.PublicId);
        return CreatedAtAction(nameof(GetById), new { id = created.PublicId }, created.ToResponse());
    }

    [HttpPatch("{id:guid}/status")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<OrderResponse>> ChangeStatus(Guid id, OrderStatusRequest request)
    {
        var order = await _orders.FindAsync(id);
        if (order is null)
        {
            return NotFound();
        }

        if (!await CanAccessAsync(order))
        {
            return Forbid();
        }

        if (order.Status != OrderStatus.New)
        {
            return Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Статус змінити неможливо",
                detail: $"Замовлення вже має статус {order.Status}. Змінювати можна лише нові замовлення.");
        }

        var newStatus = request.Status!.Value;
        if (newStatus == OrderStatus.New)
        {
            ModelState.AddModelError(nameof(request.Status), "Новий статус має бути Paid або Cancelled.");
            return ValidationProblem(ModelState);
        }

        if (newStatus == OrderStatus.Paid && string.IsNullOrWhiteSpace(request.PaymentMethod))
        {
            ModelState.AddModelError(nameof(request.PaymentMethod), "Для оплати потрібно вказати спосіб оплати.");
            return ValidationProblem(ModelState);
        }

        var productIds = order.Items
            .Where(i => i.Product is not null)
            .Select(i => (i.Product!.PublicId, i.Quantity))
            .ToList();

        order.Status = newStatus;
        order.Customer = null;
        foreach (var item in order.Items)
        {
            item.Product = null;
        }

        if (newStatus == OrderStatus.Paid)
        {
            order.Payment = new PaymentModel
            {
                Amount = order.TotalAmount,
                Method = request.PaymentMethod!.Trim(),
                PaidAt = DateTime.Now
            };
        }

        await _orders.UpdateAsync(order);

        if (newStatus == OrderStatus.Cancelled)
        {
            foreach (var (productId, quantity) in productIds)
            {
                var product = await _products.FindAsync(productId);
                if (product is not null)
                {
                    product.StockQuantity += quantity;
                    await _products.UpdateAsync(product);
                }
            }
        }

        var updated = await _orders.ReadAsync(id);
        return Ok(updated.ToResponse());
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = AppRoles.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var order = await _orders.FindAsync(id);
        if (order is null)
        {
            return NotFound();
        }

        await _orders.RemoveAsync(order);
        return NoContent();
    }

    private async Task<bool> CanAccessAsync(OrderModel order)
    {
        if (CurrentUserService.IsStaff(User))
        {
            return true;
        }

        var customer = await _currentUser.GetCustomerAsync(User);
        return customer is not null && order.CustomerId == customer.Id;
    }
}
