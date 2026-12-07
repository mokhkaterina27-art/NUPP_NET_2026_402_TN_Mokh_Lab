namespace GameOver.Infrastructure.Models;

public class OrderItemModel
{
    public int OrderId { get; set; }
    public OrderModel? Order { get; set; }
    public int ProductId { get; set; }
    public ProductModel? Product { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
