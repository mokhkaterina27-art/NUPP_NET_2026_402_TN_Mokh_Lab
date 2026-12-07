using GameOver.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace GameOver.Infrastructure;

public class GameOverContext : DbContext
{
    public GameOverContext(DbContextOptions<GameOverContext> options) : base(options)
    {
    }

    public DbSet<ProductModel> Products => Set<ProductModel>();
    public DbSet<VideoGameModel> VideoGames => Set<VideoGameModel>();
    public DbSet<GameConsoleModel> GameConsoles => Set<GameConsoleModel>();
    public DbSet<PcComponentModel> PcComponents => Set<PcComponentModel>();
    public DbSet<PriceRecordModel> PriceHistory => Set<PriceRecordModel>();
    public DbSet<CustomerModel> Customers => Set<CustomerModel>();
    public DbSet<WishlistItemModel> WishlistItems => Set<WishlistItemModel>();
    public DbSet<OrderModel> Orders => Set<OrderModel>();
    public DbSet<OrderItemModel> OrderItems => Set<OrderItemModel>();
    public DbSet<PaymentModel> Payments => Set<PaymentModel>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(GameOverContext).Assembly);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<decimal>().HaveConversion<double>();
    }
}
