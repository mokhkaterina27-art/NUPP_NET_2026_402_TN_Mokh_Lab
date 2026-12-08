using GameOver.Common.Models;

namespace GameOver.Infrastructure.Models;

public class OrderModel : IDbEntity
{
    public int Id { get; set; }
    public Guid PublicId { get; set; }
    public int CustomerId { get; set; }
    public CustomerModel? Customer { get; set; }
    public decimal TotalAmount { get; set; }
    public OrderStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }

    public List<OrderItemModel> Items { get; set; } = new();
    public PaymentModel? Payment { get; set; }
}
