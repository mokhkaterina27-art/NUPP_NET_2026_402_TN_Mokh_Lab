namespace GameOver.Infrastructure.Models;

public class GameConsoleModel : ProductModel
{
    public string PlatformCode { get; set; } = string.Empty;
    public int StorageGb { get; set; }
    public bool HasDiscDrive { get; set; }

    public override string GetCategory() => "Консоль";
}
