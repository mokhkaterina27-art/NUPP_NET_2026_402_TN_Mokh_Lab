using GameOver.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GameOver.Infrastructure.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<ProductModel>
{
    public void Configure(EntityTypeBuilder<ProductModel> builder)
    {
        builder.ToTable("Products");
        builder.UseTptMappingStrategy();

        builder.HasKey(p => p.Id);
        builder.HasIndex(p => p.PublicId).IsUnique();

        builder.Property(p => p.Title).IsRequired().HasMaxLength(200);
        builder.Property(p => p.Brand).IsRequired().HasMaxLength(100);

        builder.HasMany(p => p.PriceHistory)
            .WithOne(r => r.Product)
            .HasForeignKey(r => r.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class VideoGameConfiguration : IEntityTypeConfiguration<VideoGameModel>
{
    public void Configure(EntityTypeBuilder<VideoGameModel> builder)
    {
        builder.ToTable("VideoGames");
        builder.Property(g => g.Genre).IsRequired().HasMaxLength(50);
        builder.Property(g => g.Platform).IsRequired().HasMaxLength(50);
    }
}

public class GameConsoleConfiguration : IEntityTypeConfiguration<GameConsoleModel>
{
    public void Configure(EntityTypeBuilder<GameConsoleModel> builder)
    {
        builder.ToTable("GameConsoles");
        builder.Property(c => c.PlatformCode).IsRequired().HasMaxLength(50);
    }
}

public class PcComponentConfiguration : IEntityTypeConfiguration<PcComponentModel>
{
    public void Configure(EntityTypeBuilder<PcComponentModel> builder)
    {
        builder.ToTable("PcComponents");
        builder.Property(c => c.ComponentType).IsRequired().HasMaxLength(50);
    }
}

public class PriceRecordConfiguration : IEntityTypeConfiguration<PriceRecordModel>
{
    public void Configure(EntityTypeBuilder<PriceRecordModel> builder)
    {
        builder.ToTable("PriceHistory");
        builder.HasKey(r => r.Id);
    }
}
