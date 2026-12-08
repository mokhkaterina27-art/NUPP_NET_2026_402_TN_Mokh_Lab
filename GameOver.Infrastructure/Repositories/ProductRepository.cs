using GameOver.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace GameOver.Infrastructure.Repositories;

public class ProductRepository : Repository<ProductModel>
{
    public ProductRepository(GameOverContext context) : base(context)
    {
    }

    protected override IQueryable<ProductModel> Query()
    {
        return base.Query().Include(p => p.PriceHistory);
    }
}

public class VideoGameRepository : Repository<VideoGameModel>
{
    public VideoGameRepository(GameOverContext context) : base(context)
    {
    }

    protected override IQueryable<VideoGameModel> Query()
    {
        return base.Query().Include(g => g.PriceHistory);
    }
}

public class CustomerRepository : Repository<CustomerModel>
{
    public CustomerRepository(GameOverContext context) : base(context)
    {
    }

    protected override IQueryable<CustomerModel> Query()
    {
        return base.Query().Include(c => c.WishlistItems);
    }
}

public class OrderRepository : Repository<OrderModel>
{
    public OrderRepository(GameOverContext context) : base(context)
    {
    }

    protected override IQueryable<OrderModel> Query()
    {
        return base.Query()
            .Include(o => o.Customer)
            .Include(o => o.Items).ThenInclude(i => i.Product)
            .Include(o => o.Payment);
    }
}
