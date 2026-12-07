using GameOver.Common.Extensions;
using GameOver.Common.Models;
using GameOver.Infrastructure.Mapping;
using GameOver.Infrastructure.Models;
using GameOver.Nosql;
using MongoDB.Bson;
using MongoDB.Bson.IO;
using MongoDB.Driver;
using static ConsoleUi;

public static class Lab3NosqlDemo
{
    private const string ConnectionString = "mongodb://localhost:27017";
    private const string DatabaseName = "GameOverDb";

    public static async Task RunAsync(
        IReadOnlyList<ProductModel> products,
        IReadOnlyList<CustomerModel> customers,
        IReadOnlyList<OrderModel> orders)
    {
        Console.WriteLine($"Підключення до MongoDB: {ConnectionString}, база даних: {DatabaseName}");

        IMongoDatabase database;
        try
        {
            database = MongoDatabaseFactory.Create(ConnectionString, DatabaseName);
            await database.RunCommandAsync((Command<BsonDocument>)"{ ping: 1 }");
        }
        catch (Exception ex) when (ex is TimeoutException or MongoException)
        {
            WriteColored("MongoDB недоступна. Запустіть сервер MongoDB (служба MongoDB або mongod) і повторіть запуск.", ConsoleColor.Red);
            return;
        }

        PrintOk("З'єднання з MongoDB встановлено");

        var productRepository = new MongoRepository<ProductModel>(database, "products");
        var customerRepository = new MongoRepository<CustomerModel>(database, "customers");
        var orderRepository = new MongoRepository<OrderModel>(database, "orders");

        await productRepository.ClearAsync();
        await customerRepository.ClearAsync();
        await orderRepository.ClearAsync();

        foreach (var product in products)
        {
            await productRepository.AddAsync(product);
        }

        foreach (var customer in customers)
        {
            await customerRepository.AddAsync(customer);
        }

        foreach (var order in orders)
        {
            await orderRepository.AddAsync(order);
        }

        PrintOk($"AddAsync: у колекції products — {await productRepository.CountAsync()}, " +
                $"customers — {await customerRepository.CountAsync()}, orders — {await orderRepository.CountAsync()} документів");

        var firstProduct = await productRepository.GetByIdAsync(products[0].Id);
        PrintOk($"GetByIdAsync({firstProduct.Id}): {firstProduct.GetCategory()} «{firstProduct.Title}», " +
                $"тип відновлено як {firstProduct.GetType().Name}");

        decimal oldPrice = firstProduct.Price;
        firstProduct.Price = Math.Round(oldPrice * 0.9m, 2);
        await productRepository.Update(firstProduct);
        var updated = await productRepository.GetByIdAsync(firstProduct.Id);
        PrintOk($"Update: ціна «{updated.Title}» {oldPrice.ToUah()} → {updated.Price.ToUah()}");

        var newGame = VideoGame.CreateNew().ToModel();
        await productRepository.AddAsync(newGame);
        PrintOk($"AddAsync нового товару без Id: отримав Id = {newGame.Id} з колекції counters");

        var lastOrder = orders[^1];
        await orderRepository.Delete(lastOrder);
        PrintOk($"Delete: замовлення #{lastOrder.Id} видалено, в колекції orders — {await orderRepository.CountAsync()} документів");

        var allProducts = (await productRepository.GetAllAsync()).ToList();
        Console.WriteLine();
        Console.WriteLine($"GetAllAsync: {allProducts.Count} товарів, перші 5:");
        Lab3Demo.PrintModelsTable(allProducts.Take(5));

        var rawOrders = database.GetCollection<BsonDocument>("orders");
        var filter = Builders<BsonDocument>.Filter.And(
            Builders<BsonDocument>.Filter.SizeGt("Items", 1),
            Builders<BsonDocument>.Filter.Exists("Payment"));
        var sampleOrder = await rawOrders.Find(filter).FirstOrDefaultAsync()
                          ?? await rawOrders.Find(FilterDefinition<BsonDocument>.Empty).FirstAsync();

        Console.WriteLine("Документ замовлення в MongoDB (позиції та оплата вкладені в один документ):");
        WriteColored(sampleOrder.ToJson(new JsonWriterSettings { Indent = true }), ConsoleColor.DarkGray);
    }
}
