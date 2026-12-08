using GameOver.Infrastructure.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace GameOver.Infrastructure.Identity;

public class ApplicationUserManager : UserManager<ApplicationUser>
{
    private readonly GameOverContext _context;

    public ApplicationUserManager(
        IUserStore<ApplicationUser> store,
        IOptions<IdentityOptions> optionsAccessor,
        IPasswordHasher<ApplicationUser> passwordHasher,
        IEnumerable<IUserValidator<ApplicationUser>> userValidators,
        IEnumerable<IPasswordValidator<ApplicationUser>> passwordValidators,
        ILookupNormalizer keyNormalizer,
        IdentityErrorDescriber errors,
        IServiceProvider services,
        ILogger<UserManager<ApplicationUser>> logger,
        GameOverContext context)
        : base(store, optionsAccessor, passwordHasher, userValidators, passwordValidators,
            keyNormalizer, errors, services, logger)
    {
        _context = context;
    }

    public override async Task<IdentityResult> CreateAsync(ApplicationUser user, string password)
    {
        var result = await base.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            return result;
        }

        if (user.CustomerId is null)
        {
            string email = user.Email ?? user.UserName ?? string.Empty;
            var customer = new CustomerModel
            {
                PublicId = Guid.NewGuid(),
                FirstName = string.IsNullOrWhiteSpace(user.FirstName) ? email.Split('@')[0] : user.FirstName,
                LastName = user.LastName,
                Email = email,
                RegisteredAt = DateTime.Now
            };

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            user.CustomerId = customer.Id;
            var updateResult = await UpdateAsync(user);
            if (!updateResult.Succeeded)
            {
                return updateResult;
            }
        }

        return await AddToRoleAsync(user, AppRoles.Customer);
    }
}
