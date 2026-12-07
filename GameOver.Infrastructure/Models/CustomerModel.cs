namespace GameOver.Infrastructure.Models;

public class CustomerModel : IDbEntity
{
    public int Id { get; set; }
    public Guid PublicId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime RegisteredAt { get; set; }
    public decimal Balance { get; set; }
    public int BonusPoints { get; set; }

    public List<OrderModel> Orders { get; set; } = new();
    public List<WishlistItemModel> WishlistItems { get; set; } = new();
}
