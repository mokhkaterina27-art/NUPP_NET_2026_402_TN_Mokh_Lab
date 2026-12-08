using System.ComponentModel.DataAnnotations;
using GameOver.Common.Models;

namespace GameOver.REST.Models;

public class OrderResponse
{
    public Guid Id { get; init; }
    public Guid CustomerId { get; init; }
    public string CustomerName { get; init; } = string.Empty;
    public OrderStatus Status { get; init; }
    public decimal TotalAmount { get; init; }
    public DateTime CreatedAt { get; init; }
    public IReadOnlyList<OrderItemResponse> Items { get; init; } = Array.Empty<OrderItemResponse>();
    public PaymentResponse? Payment { get; init; }
}

public class OrderItemResponse
{
    public Guid ProductId { get; init; }
    public string ProductTitle { get; init; } = string.Empty;
    public int Quantity { get; init; }
    public decimal UnitPrice { get; init; }
}

public class PaymentResponse
{
    public string Method { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public DateTime PaidAt { get; init; }
}

public class OrderCreateRequest
{
    public Guid? CustomerId { get; set; }

    [Required]
    [MinLength(1)]
    public List<OrderItemRequest> Items { get; set; } = new();
}

public class OrderItemRequest
{
    public Guid ProductId { get; set; }

    [Range(1, 100)]
    public int Quantity { get; set; } = 1;
}

public class OrderStatusRequest
{
    [Required]
    public OrderStatus? Status { get; set; }

    [StringLength(50)]
    public string? PaymentMethod { get; set; }
}
