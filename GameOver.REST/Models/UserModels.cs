using System.ComponentModel.DataAnnotations;

namespace GameOver.REST.Models;

public class UserResponse
{
    public string Id { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public IReadOnlyList<string> Roles { get; init; } = Array.Empty<string>();
}

public class UserRoleRequest
{
    [Required]
    public string Role { get; set; } = string.Empty;
}
