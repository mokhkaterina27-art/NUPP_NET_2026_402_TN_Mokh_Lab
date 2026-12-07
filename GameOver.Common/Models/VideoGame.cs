namespace GameOver.Common.Models;

public class VideoGame : Product
{
    private static readonly string[] RandomTitles =
        { "Зоряний кур'єр", "Тіні Карпат", "Кібер-Козак", "Пікселі Полтави", "Останній сервер" };

    private static readonly string[] RandomGenres = { "Пригоди", "Шутер", "Стратегія", "Головоломка", "Гонки" };

    private static readonly string[] RandomPlatforms = { "PC", "PS5", "Xbox Series", "Switch" };

    public string Genre { get; set; } = string.Empty;
    public string Platform { get; set; } = string.Empty;
    public int AgeRating { get; set; }
    public bool IsDigital { get; set; }

    public VideoGame()
    {
    }

    public VideoGame(string title, string publisher, decimal price, int stockQuantity, DateTime releaseDate,
        string genre, string platform, int ageRating, bool isDigital)
        : base(title, publisher, price, stockQuantity, releaseDate)
    {
        Genre = genre;
        Platform = platform;
        AgeRating = ageRating;
        IsDigital = isDigital;
    }

    public static VideoGame CreateRandom()
    {
        var random = Random.Shared;
        string title = RandomTitles[random.Next(RandomTitles.Length)];
        string genre = RandomGenres[random.Next(RandomGenres.Length)];
        string platform = RandomPlatforms[random.Next(RandomPlatforms.Length)];
        decimal price = random.Next(199, 1999);
        int[] ratings = { 3, 7, 12, 16, 18 };

        return new VideoGame(title, "Indie Studio UA", price, random.Next(1, 100),
            DateTime.Today.AddDays(-random.Next(30, 2000)), genre, platform,
            ratings[random.Next(ratings.Length)], random.Next(2) == 0);
    }

    public bool IsAllowedForAge(int age) => age >= AgeRating;

    public override string GetCategory() => "Відеогра";

    public override string GetInfo()
    {
        string format = IsDigital ? "цифрова" : "диск";
        return $"{base.GetInfo()} Жанр: {Genre}, платформа: {Platform}, {AgeRating}+, {format}";
    }
}
