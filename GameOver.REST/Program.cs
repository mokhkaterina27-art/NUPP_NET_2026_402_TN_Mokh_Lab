using System.Text.Json.Serialization;
using GameOver.Common.Interfaces;
using GameOver.Infrastructure;
using GameOver.Infrastructure.Models;
using GameOver.Infrastructure.Repositories;
using GameOver.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

string databasePath = DatabasePath.Resolve();
Directory.CreateDirectory(Path.GetDirectoryName(databasePath)!);

builder.Services.AddDbContext<GameOverContext>(options =>
    options.UseSqlite($"Data Source={databasePath}"));

builder.Services.AddScoped(typeof(IEntityRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IEntityRepository<ProductModel>, ProductRepository>();
builder.Services.AddScoped<IEntityRepository<VideoGameModel>, VideoGameRepository>();
builder.Services.AddScoped<IEntityRepository<CustomerModel>, CustomerRepository>();
builder.Services.AddScoped<IEntityRepository<OrderModel>, OrderRepository>();
builder.Services.AddScoped(typeof(ICrudServiceAsync<>), typeof(RepositoryCrudService<>));

builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddOpenApi();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<GameOverContext>();
    context.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "GameOver API v1");
        options.DocumentTitle = "GameOver API";
    });
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
