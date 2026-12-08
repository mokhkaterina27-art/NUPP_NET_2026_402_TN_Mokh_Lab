using System.ComponentModel.DataAnnotations;
using GameOver.Common.Interfaces;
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
[Route("api/customers")]
[Produces("application/json")]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status403Forbidden)]
public class CustomersController : ControllerBase
{
    private readonly ICrudServiceAsync<CustomerModel> _customers;
    private readonly ICrudServiceAsync<OrderModel> _orders;
    private readonly CurrentUserService _currentUser;

    public CustomersController(
        ICrudServiceAsync<CustomerModel> customers,
        ICrudServiceAsync<OrderModel> orders,
        CurrentUserService currentUser)
    {
        _customers = customers;
        _orders = orders;
        _currentUser = currentUser;
    }

    [HttpGet]
    [Authorize(Roles = AppRoles.Staff)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResponse<CustomerResponse>>> GetAll(
        [FromQuery, Range(1, int.MaxValue)] int page = 1,
        [FromQuery, Range(1, 100)] int pageSize = 10)
    {
        var customers = await _customers.ReadAllAsync(page, pageSize);

        return Ok(new PagedResponse<CustomerResponse>
        {
            Page = page,
            PageSize = pageSize,
            Items = customers.Select(c => c.ToResponse()).ToList()
        });
    }

    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CustomerResponse>> GetMe()
    {
        var customer = await _currentUser.GetCustomerAsync(User);
        if (customer is null)
        {
            return NotFound();
        }

        return Ok(customer.ToResponse());
    }

    [HttpGet("{id:guid}")]
    [Authorize(Roles = AppRoles.Staff)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CustomerResponse>> GetById(Guid id)
    {
        var customer = await _customers.FindAsync(id);
        if (customer is null)
        {
            return NotFound();
        }

        return Ok(customer.ToResponse());
    }

    [HttpGet("{id:guid}/orders")]
    [Authorize(Roles = AppRoles.Staff)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IEnumerable<OrderResponse>>> GetOrders(Guid id)
    {
        var customer = await _customers.FindAsync(id);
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

    [HttpPost]
    [Authorize(Roles = AppRoles.Staff)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CustomerResponse>> Create(CustomerCreateRequest request)
    {
        var customer = request.ToModel();

        if (!await _customers.CreateAsync(customer))
        {
            return Conflict();
        }

        return CreatedAtAction(nameof(GetById), new { id = customer.PublicId }, customer.ToResponse());
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = AppRoles.Staff)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, CustomerUpdateRequest request)
    {
        var customer = await _customers.FindAsync(id);
        if (customer is null)
        {
            return NotFound();
        }

        request.ApplyTo(customer);
        await _customers.UpdateAsync(customer);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = AppRoles.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var customer = await _customers.FindAsync(id);
        if (customer is null)
        {
            return NotFound();
        }

        await _customers.RemoveAsync(customer);
        return NoContent();
    }
}
