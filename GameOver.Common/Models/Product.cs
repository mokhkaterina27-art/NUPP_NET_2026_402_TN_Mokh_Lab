using System.Text.Json.Serialization;
using GameOver.Common.Interfaces;

namespace GameOver.Common.Models;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(VideoGame), "game")]
[JsonDerivedType(typeof(GameConsole), "console")]
[JsonDerivedType(typeof(PcComponent), "component")]
public abstract class Product : IEntity
{
    private static int _createdCount;

    public static readonly string StoreName;

    public static readonly string Currency;

    static Product()
    {
        StoreName = "GameOver";
        Currency = "грн";
        _createdCount = 0;
    }

    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public DateTime ReleaseDate { get; set; }
    public List<decimal> PriceHistory { get; set; } = new();

    public event PriceChangedHandler? PriceChanged;

    protected Product()
    {
        Id = Guid.NewGuid();
        Interlocked.Increment(ref _createdCount);
    }

    protected Product(string title, string brand, decimal price, int stockQuantity, DateTime releaseDate) : this()
    {
        Title = title;
        Brand = brand;
        Price = price;
        StockQuantity = stockQuantity;
        ReleaseDate = releaseDate;
        PriceHistory.Add(price);
    }

    public static int GetCreatedCount() => _createdCount;

    public void ChangePrice(decimal newPrice)
    {
        if (newPrice <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(newPrice), "Ціна має бути більшою за 0.");
        }

        newPrice = Math.Round(newPrice, 2);
        if (newPrice == Price)
        {
            return;
        }

        decimal oldPrice = Price;
        Price = newPrice;
        PriceHistory.Add(newPrice);

        PriceChanged?.Invoke(this, oldPrice, newPrice);
    }

    public void ApplyDiscount(decimal percent)
    {
        if (percent <= 0 || percent >= 100)
        {
            throw new ArgumentOutOfRangeException(nameof(percent), "Знижка має бути від 0 до 100%.");
        }

        ChangePrice(Price * (1 - percent / 100m));
    }

    public bool IsInStock() => StockQuantity > 0;

    public void ReduceStock(int quantity = 1)
    {
        if (quantity > StockQuantity)
        {
            throw new InvalidOperationException($"Товару «{Title}» недостатньо на складі (залишок: {StockQuantity}).");
        }

        StockQuantity -= quantity;
    }

    public abstract string GetCategory();

    public virtual string GetInfo()
    {
        return $"{Title} ({Brand}), {Price:F2} {Currency}, на складі: {StockQuantity} шт.";
    }

    public override string ToString() => GetInfo();
}
