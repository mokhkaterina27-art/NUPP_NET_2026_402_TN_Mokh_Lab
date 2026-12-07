namespace GameOver.Infrastructure.Models;

public class PriceRecordModel
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public ProductModel? Product { get; set; }
    public decimal Price { get; set; }
    public DateTime ChangedAt { get; set; }
}
