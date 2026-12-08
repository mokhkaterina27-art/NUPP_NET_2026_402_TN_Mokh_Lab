namespace GameOver.Infrastructure.Identity;

public static class AppRoles
{
    public const string Admin = "Admin";
    public const string Manager = "Manager";
    public const string Customer = "Customer";

    public const string Staff = Admin + "," + Manager;

    public static readonly IReadOnlyList<string> All = new[] { Admin, Manager, Customer };
}
