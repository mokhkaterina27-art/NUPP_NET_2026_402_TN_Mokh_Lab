using System.Text.Json.Serialization;

namespace GameOver.Infrastructure.Models;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(VideoGameModel), "game")]
[JsonDerivedType(typeof(GameConsoleModel), "console")]
[JsonDerivedType(typeof(PcComponentModel), "component")]
public abstract class ProductModel : IDbEntity
{
    public int Id { get; set; }
    public Guid PublicId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public DateTime ReleaseDate { get; set; }

    public List<PriceRecordModel> PriceHistory { get; set; } = new();
    public List<OrderItemModel> OrderItems { get; set; } = new();
    public List<WishlistItemModel> WishlistItems { get; set; } = new();

    public abstract string GetCategory();
}
