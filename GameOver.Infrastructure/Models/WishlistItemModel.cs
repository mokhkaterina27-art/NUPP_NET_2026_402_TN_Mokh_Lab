namespace GameOver.Infrastructure.Models;

public class WishlistItemModel
{
    public int CustomerId { get; set; }
    public CustomerModel? Customer { get; set; }
    public int ProductId { get; set; }
    public ProductModel? Product { get; set; }
    public DateTime AddedAt { get; set; }
}
