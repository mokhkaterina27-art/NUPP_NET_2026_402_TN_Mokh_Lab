namespace GameOver.Infrastructure.Models;

public class PcComponentModel : ProductModel
{
    public string ComponentType { get; set; } = string.Empty;
    public int WarrantyMonths { get; set; }
    public int PowerWatts { get; set; }

    public override string GetCategory() => "Комплектуюча";
}
