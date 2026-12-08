using System.Security.Claims;
using GameOver.Infrastructure.Identity;
using GameOver.Infrastructure.Models;
using GameOver.Infrastructure.Repositories;
using Microsoft.AspNetCore.Identity;

namespace GameOver.REST.Services;

public class CurrentUserService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IEntityRepository<CustomerModel> _customers;

    public CurrentUserService(UserManager<ApplicationUser> userManager, IEntityRepository<CustomerModel> customers)
    {
        _userManager = userManager;
        _customers = customers;
    }

    public static bool IsStaff(ClaimsPrincipal principal)
    {
        return principal.IsInRole(AppRoles.Admin) || principal.IsInRole(AppRoles.Manager);
    }

    public async Task<CustomerModel?> GetCustomerAsync(ClaimsPrincipal principal)
    {
        var user = await _userManager.GetUserAsync(principal);
        if (user?.CustomerId is not int customerId)
        {
            return null;
        }

        try
        {
            return await _customers.GetByIdAsync(customerId);
        }
        catch (KeyNotFoundException)
        {
            return null;
        }
    }
}
