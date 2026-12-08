namespace GameOver.Common.Models;

public class PcComponent : Product
{
    private static readonly (string Type, int MinWatts, int MaxWatts, int MinPrice, int MaxPrice)[] Types =
    {
        ("Відеокарта", 120, 450, 9000, 80000),
        ("Процесор", 65, 170, 3000, 30000),
        ("SSD", 3, 10, 1200, 9000),
        ("Оперативна пам'ять", 3, 12, 1000, 8000),
        ("Материнська плата", 20, 80, 3000, 20000)
    };

    private static readonly string[] Brands = { "ASUS", "MSI", "Gigabyte", "Kingston", "Samsung" };

    private static readonly int[] WarrantyOptions = { 12, 24, 36 };

    public string ComponentType { get; set; } = string.Empty;
    public int WarrantyMonths { get; set; }
    public int PowerWatts { get; set; }

    public PcComponent()
    {
    }

    public PcComponent(string title, string brand, decimal price, int stockQuantity, DateTime releaseDate,
        string componentType, int warrantyMonths, int powerWatts)
        : base(title, brand, price, stockQuantity, releaseDate)
    {
        ComponentType = componentType;
        WarrantyMonths = warrantyMonths;
        PowerWatts = powerWatts;
    }

    public static PcComponent CreateNew()
    {
        var random = Random.Shared;
        var (type, minWatts, maxWatts, minPrice, maxPrice) = Types[random.Next(Types.Length)];
        string brand = Brands[random.Next(Brands.Length)];

        return new PcComponent($"{type} {brand} X{random.Next(100, 1000)}", brand, random.Next(minPrice, maxPrice),
            random.Next(0, 40), DateTime.Today.AddDays(-random.Next(30, 1200)), type,
            WarrantyOptions[random.Next(WarrantyOptions.Length)], random.Next(minWatts, maxWatts + 1));
    }

    public decimal EstimateMonthlyEnergyCost(double hoursPerDay, decimal pricePerKwh)
    {
        decimal kwhPerMonth = (decimal)(PowerWatts * hoursPerDay * 30 / 1000.0);
        return Math.Round(kwhPerMonth * pricePerKwh, 2);
    }

    public override string GetCategory() => "Комплектуюча";

    public override string GetInfo()
    {
        return $"{base.GetInfo()} Тип: {ComponentType}, гарантія: {WarrantyMonths} міс., споживання: {PowerWatts} Вт";
    }
}
