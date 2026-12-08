using System.Text.Json.Serialization;
using GameOver.Common.Interfaces;
using GameOver.Infrastructure;
using GameOver.Infrastructure.Identity;
using GameOver.Infrastructure.Models;
using GameOver.Infrastructure.Repositories;
using GameOver.Infrastructure.Services;
using GameOver.REST.Identity;
using GameOver.REST.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

string? connectionString = builder.Configuration.GetConnectionString("GameOver");
if (string.IsNullOrWhiteSpace(connectionString))
{
    string databasePath = DatabasePath.Resolve();
    Directory.CreateDirectory(Path.GetDirectoryName(databasePath)!);
    connectionString = $"Data Source={databasePath}";
}

builder.Services.AddDbContext<GameOverContext>(options => options.UseSqlite(connectionString));

builder.Services.AddScoped(typeof(IEntityRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IEntityRepository<ProductModel>, ProductRepository>();
builder.Services.AddScoped<IEntityRepository<VideoGameModel>, VideoGameRepository>();
builder.Services.AddScoped<IEntityRepository<CustomerModel>, CustomerRepository>();
builder.Services.AddScoped<IEntityRepository<OrderModel>, OrderRepository>();
builder.Services.AddScoped(typeof(ICrudServiceAsync<>), typeof(RepositoryCrudService<>));
builder.Services.AddScoped<CurrentUserService>();

builder.Services.AddAuthorization();
builder.Services.AddIdentityApiEndpoints<ApplicationUser>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 8;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<GameOverContext>()
    .AddUserManager<ApplicationUserManager>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Events.OnRedirectToLogin = context =>
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return Task.CompletedTask;
    };
    options.Events.OnRedirectToAccessDenied = context =>
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        return Task.CompletedTask;
    };
});

builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes = new Dictionary<string, IOpenApiSecurityScheme>
        {
            ["Bearer"] = new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                In = ParameterLocation.Header,
                Description = "accessToken з відповіді POST /api/auth/login"
            }
        };

        foreach (var operation in document.Paths.Values.SelectMany(path => path.Operations!))
        {
            operation.Value.Security ??= [];
            operation.Value.Security.Add(new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("Bearer", document)] = []
            });
        }

        return Task.CompletedTask;
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<GameOverContext>();
    await context.Database.MigrateAsync();
    await IdentitySeeder.SeedAsync(scope.ServiceProvider, app.Configuration);
}

app.MapOpenApi();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/openapi/v1.json", "GameOver API v1");
    options.DocumentTitle = "GameOver API";
});

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapGroup("/api/auth")
    .MapIdentityApi<ApplicationUser>()
    .WithTags("Auth");

app.MapControllers();

app.Run();
