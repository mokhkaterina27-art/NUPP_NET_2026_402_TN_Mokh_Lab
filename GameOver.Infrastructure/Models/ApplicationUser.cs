using Microsoft.AspNetCore.Identity;

namespace GameOver.Infrastructure.Models;

public class ApplicationUser : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime RegisteredAt { get; set; } = DateTime.Now;
    public int? CustomerId { get; set; }
    public CustomerModel? Customer { get; set; }
}
