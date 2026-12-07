using System.Text.Json.Serialization;
using GameOver.Common.Interfaces;

namespace GameOver.Common.Models;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum OrderStatus
{
    New,
    Paid,
    Cancelled
}

public class Order : IEntity
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public List<Guid> ProductIds { get; set; } = new();
    public decimal TotalAmount { get; set; }
    public OrderStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }

    public event EventHandler<Product>? ItemAdded;

    public event Action<Order>? StatusChanged;

    public Order()
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.Now;
        Status = OrderStatus.New;
    }

    public Order(Customer customer) : this()
    {
        CustomerId = customer.Id;
    }

    public void AddProduct(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);
        EnsureStatus(OrderStatus.New);

        if (!product.IsInStock())
        {
            throw new InvalidOperationException($"Товару «{product.Title}» немає в наявності.");
        }

        product.ReduceStock();
        ProductIds.Add(product.Id);
        TotalAmount += product.Price;

        ItemAdded?.Invoke(this, product);
    }

    public void Pay(Customer customer)
    {
        EnsureStatus(OrderStatus.New);

        if (customer.Id != CustomerId)
        {
            throw new InvalidOperationException("Оплатити замовлення може лише покупець, який його створив.");
        }

        if (ProductIds.Count == 0)
        {
            throw new InvalidOperationException("Не можна оплатити порожнє замовлення.");
        }

        customer.Withdraw(TotalAmount);
        customer.OwnedProductIds.AddRange(ProductIds);
        customer.AddBonusForPurchase(TotalAmount);

        SetStatus(OrderStatus.Paid);
    }

    public void Cancel(Func<Guid, Product> findProduct)
    {
        EnsureStatus(OrderStatus.New);

        foreach (var productId in ProductIds)
        {
            findProduct(productId).StockQuantity++;
        }

        SetStatus(OrderStatus.Cancelled);
    }

    public string GetInfo()
    {
        string shortId = Id.ToString()[..8];
        return $"Замовлення {shortId}: товарів {ProductIds.Count}, сума {TotalAmount:F2} {Product.Currency}, " +
               $"статус: {StatusToText(Status)}";
    }

    public static string StatusToText(OrderStatus status) => status switch
    {
        OrderStatus.New => "новий",
        OrderStatus.Paid => "оплачено",
        OrderStatus.Cancelled => "скасовано",
        _ => status.ToString()
    };

    public override string ToString() => GetInfo();

    private void EnsureStatus(OrderStatus expected)
    {
        if (Status != expected)
        {
            throw new InvalidOperationException(
                $"Дія неможлива: замовлення має статус «{StatusToText(Status)}».");
        }
    }

    private void SetStatus(OrderStatus newStatus)
    {
        Status = newStatus;
        StatusChanged?.Invoke(this);
    }
}
