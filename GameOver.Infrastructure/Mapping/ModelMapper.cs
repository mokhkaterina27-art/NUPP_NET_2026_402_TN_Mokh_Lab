using GameOver.Common.Models;
using GameOver.Infrastructure.Models;

namespace GameOver.Infrastructure.Mapping;

public static class ModelMapper
{
    public static ProductModel ToModel(this Product product)
    {
        ProductModel model = product switch
        {
            VideoGame game => new VideoGameModel
            {
                Genre = game.Genre,
                Platform = game.Platform,
                AgeRating = game.AgeRating,
                IsDigital = game.IsDigital
            },
            GameConsole console => new GameConsoleModel
            {
                PlatformCode = console.PlatformCode,
                StorageGb = console.StorageGb,
                HasDiscDrive = console.HasDiscDrive
            },
            PcComponent component => new PcComponentModel
            {
                ComponentType = component.ComponentType,
                WarrantyMonths = component.WarrantyMonths,
                PowerWatts = component.PowerWatts
            },
            _ => throw new NotSupportedException($"Невідомий тип товару: {product.GetType().Name}")
        };

        model.PublicId = product.Id;
        model.Title = product.Title;
        model.Brand = product.Brand;
        model.Price = product.Price;
        model.StockQuantity = product.StockQuantity;
        model.ReleaseDate = product.ReleaseDate;
        model.PriceHistory = product.PriceHistory
            .Select(price => new PriceRecordModel { Price = price, ChangedAt = DateTime.Now })
            .ToList();

        return model;
    }

    public static CustomerModel ToModel(this Customer customer)
    {
        return new CustomerModel
        {
            PublicId = customer.Id,
            FirstName = customer.FirstName,
            LastName = customer.LastName,
            Email = customer.Email,
            RegisteredAt = customer.RegisteredAt,
            Balance = customer.Balance,
            BonusPoints = customer.BonusPoints
        };
    }
}
