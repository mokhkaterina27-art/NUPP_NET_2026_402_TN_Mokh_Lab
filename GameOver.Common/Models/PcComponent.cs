namespace GameOver.Common.Models;

public class PcComponent : Product
{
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
