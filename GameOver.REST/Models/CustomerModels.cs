using System.ComponentModel.DataAnnotations;

namespace GameOver.REST.Models;

public class CustomerResponse
{
    public Guid Id { get; init; }
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public DateTime RegisteredAt { get; init; }
    public decimal Balance { get; init; }
    public int BonusPoints { get; init; }
}

public class CustomerCreateRequest
{
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(200)]
    public string Email { get; set; } = string.Empty;

    [Range(0, 10_000_000)]
    public decimal Balance { get; set; }
}

public class CustomerUpdateRequest
{
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(200)]
    public string Email { get; set; } = string.Empty;

    [Range(0, 10_000_000)]
    public decimal Balance { get; set; }

    [Range(0, 1_000_000)]
    public int BonusPoints { get; set; }
}
