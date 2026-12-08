using System.ComponentModel.DataAnnotations;

namespace GameOver.REST.Models;

public class GameResponse
{
    public Guid Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Publisher { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public int StockQuantity { get; init; }
    public DateTime ReleaseDate { get; init; }
    public string Genre { get; init; } = string.Empty;
    public string Platform { get; init; } = string.Empty;
    public int AgeRating { get; init; }
    public bool IsDigital { get; init; }
    public IReadOnlyList<PricePointResponse> PriceHistory { get; init; } = Array.Empty<PricePointResponse>();
}

public class PricePointResponse
{
    public decimal Price { get; init; }
    public DateTime ChangedAt { get; init; }
}

public class GameRequest
{
    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string Publisher { get; set; } = string.Empty;

    [Range(0.01, 1_000_000)]
    public decimal Price { get; set; }

    [Range(0, 100_000)]
    public int StockQuantity { get; set; }

    public DateTime ReleaseDate { get; set; }

    [Required]
    [StringLength(50, MinimumLength = 1)]
    public string Genre { get; set; } = string.Empty;

    [Required]
    [StringLength(50, MinimumLength = 1)]
    public string Platform { get; set; } = string.Empty;

    [Range(0, 18)]
    public int AgeRating { get; set; }

    public bool IsDigital { get; set; }
}

public class GamePriceRequest
{
    [Range(0.01, 1_000_000)]
    public decimal Price { get; set; }
}
