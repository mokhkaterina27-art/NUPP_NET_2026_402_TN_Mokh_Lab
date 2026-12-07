namespace GameOver.Infrastructure.Models;

public class PaymentModel
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public OrderModel? Order { get; set; }
    public decimal Amount { get; set; }
    public string Method { get; set; } = string.Empty;
    public DateTime PaidAt { get; set; }
}
