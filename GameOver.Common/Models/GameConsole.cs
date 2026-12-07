namespace GameOver.Common.Models;

public class GameConsole : Product
{
    public string PlatformCode { get; set; } = string.Empty;
    public int StorageGb { get; set; }
    public bool HasDiscDrive { get; set; }

    public GameConsole()
    {
    }

    public GameConsole(string title, string brand, decimal price, int stockQuantity, DateTime releaseDate,
        string platformCode, int storageGb, bool hasDiscDrive)
        : base(title, brand, price, stockQuantity, releaseDate)
    {
        PlatformCode = platformCode;
        StorageGb = storageGb;
        HasDiscDrive = hasDiscDrive;
    }

    public bool CanRun(VideoGame game)
    {
        bool samePlatform = string.Equals(game.Platform, PlatformCode, StringComparison.OrdinalIgnoreCase);
        return samePlatform && (game.IsDigital || HasDiscDrive);
    }

    public override string GetCategory() => "Консоль";

    public override string GetInfo()
    {
        string drive = HasDiscDrive ? "з дисководом" : "без дисковода";
        return $"{base.GetInfo()} Платформа: {PlatformCode}, пам'ять: {StorageGb} ГБ, {drive}";
    }
}
