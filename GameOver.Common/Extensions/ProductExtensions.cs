using GameOver.Common.Models;

namespace GameOver.Common.Extensions;

public static class ProductExtensions
{
    public static string ToShortInfo(this Product product)
    {
        return $"{product.GetCategory()} «{product.Title}» — {product.Price.ToUah()}";
    }

    public static string ToUah(this decimal amount) => $"{amount:N2} {Product.Currency}";

    public static decimal GetLowestPrice(this Product product)
    {
        return product.PriceHistory.Count > 0 ? product.PriceHistory.Min() : product.Price;
    }

    public static bool IsOnSale(this Product product)
    {
        return product.PriceHistory.Count > 1 && product.Price < product.PriceHistory.Max();
    }

    public static decimal TotalStockValue(this IEnumerable<Product> products)
    {
        return products.Sum(p => p.Price * p.StockQuantity);
    }
}
