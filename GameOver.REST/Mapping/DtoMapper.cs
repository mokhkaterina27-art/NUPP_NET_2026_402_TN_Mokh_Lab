using GameOver.Infrastructure.Models;
using GameOver.REST.Models;

namespace GameOver.REST.Mapping;

public static class DtoMapper
{
    public static GameResponse ToResponse(this VideoGameModel game)
    {
        return new GameResponse
        {
            Id = game.PublicId,
            Title = game.Title,
            Publisher = game.Brand,
            Price = game.Price,
            StockQuantity = game.StockQuantity,
            ReleaseDate = game.ReleaseDate,
            Genre = game.Genre,
            Platform = game.Platform,
            AgeRating = game.AgeRating,
            IsDigital = game.IsDigital,
            PriceHistory = game.PriceHistory
                .OrderBy(r => r.ChangedAt)
                .Select(r => new PricePointResponse { Price = r.Price, ChangedAt = r.ChangedAt })
                .ToList()
        };
    }

    public static VideoGameModel ToModel(this GameRequest request, Guid id)
    {
        return new VideoGameModel
        {
            PublicId = id,
            Title = request.Title.Trim(),
            Brand = request.Publisher.Trim(),
            Price = request.Price,
            StockQuantity = request.StockQuantity,
            ReleaseDate = request.ReleaseDate,
            Genre = request.Genre.Trim(),
            Platform = request.Platform.Trim(),
            AgeRating = request.AgeRating,
            IsDigital = request.IsDigital
        };
    }

    public static CustomerResponse ToResponse(this CustomerModel customer)
    {
        return new CustomerResponse
        {
            Id = customer.PublicId,
            FirstName = customer.FirstName,
            LastName = customer.LastName,
            Email = customer.Email,
            RegisteredAt = customer.RegisteredAt,
            Balance = customer.Balance,
            BonusPoints = customer.BonusPoints
        };
    }

    public static CustomerModel ToModel(this CustomerCreateRequest request)
    {
        return new CustomerModel
        {
            PublicId = Guid.NewGuid(),
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Email = request.Email.Trim(),
            Balance = request.Balance,
            RegisteredAt = DateTime.Now
        };
    }

    public static void ApplyTo(this CustomerUpdateRequest request, CustomerModel customer)
    {
        customer.FirstName = request.FirstName.Trim();
        customer.LastName = request.LastName.Trim();
        customer.Email = request.Email.Trim();
        customer.Balance = request.Balance;
        customer.BonusPoints = request.BonusPoints;
    }

    public static OrderResponse ToResponse(this OrderModel order)
    {
        return new OrderResponse
        {
            Id = order.PublicId,
            CustomerId = order.Customer?.PublicId ?? Guid.Empty,
            CustomerName = order.Customer is null ? string.Empty : $"{order.Customer.FirstName} {order.Customer.LastName}",
            Status = order.Status,
            TotalAmount = order.TotalAmount,
            CreatedAt = order.CreatedAt,
            Items = order.Items
                .Select(i => new OrderItemResponse
                {
                    ProductId = i.Product?.PublicId ?? Guid.Empty,
                    ProductTitle = i.Product?.Title ?? string.Empty,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice
                })
                .ToList(),
            Payment = order.Payment is null
                ? null
                : new PaymentResponse
                {
                    Method = order.Payment.Method,
                    Amount = order.Payment.Amount,
                    PaidAt = order.Payment.PaidAt
                }
        };
    }
}
