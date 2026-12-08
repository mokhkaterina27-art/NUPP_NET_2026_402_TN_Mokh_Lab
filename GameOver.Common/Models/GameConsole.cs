namespace GameOver.Common.Models;

public class GameConsole : Product
{
    private static readonly (string Title, string Brand, string Platform, bool HasDiscDrive)[] ConsoleModels =
    {
        ("PlayStation 5 Slim", "Sony", "PS5", true),
        ("PlayStation 5 Digital Edition", "Sony", "PS5", false),
        ("PlayStation 5 Pro", "Sony", "PS5", false),
        ("Xbox Series X", "Microsoft", "Xbox Series", true),
        ("Xbox Series S", "Microsoft", "Xbox Series", false)
    };

    private static readonly int[] StorageOptions = { 512, 1000, 2000 };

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

    public static GameConsole CreateNew()
    {
        var random = Random.Shared;
        var (title, brand, platform, hasDiscDrive) = ConsoleModels[random.Next(ConsoleModels.Length)];

        return new GameConsole(title, brand, random.Next(9000, 32000), random.Next(0, 30),
            DateTime.Today.AddDays(-random.Next(100, 1500)), platform,
            StorageOptions[random.Next(StorageOptions.Length)], hasDiscDrive);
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
