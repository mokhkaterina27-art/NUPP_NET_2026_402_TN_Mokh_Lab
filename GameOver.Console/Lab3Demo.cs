using GameOver.Common.Extensions;
using GameOver.Common.Models;
using GameOver.Infrastructure;
using GameOver.Infrastructure.Mapping;
using GameOver.Infrastructure.Models;
using GameOver.Infrastructure.Repositories;
using GameOver.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using static ConsoleUi;

public static class Lab3Demo
{
    private const int ProductsCount = 30;
    private const int CustomersCount = 10;
    private const int OrdersCount = 20;
    private const int PageSize = 5;

    private static readonly string[] PaymentMethods = { "Банківська картка", "Apple Pay", "Google Pay", "Готівка" };

    public static async Task RunAsync()
    {
        PrintTitle($"ЛАБОРАТОРНА РОБОТА №3  |  Магазин «{Product.StoreName}»: Entity Framework Core і SQLite");

        string databasePath = DatabasePath.Resolve();
        string exportFolder = Path.Combine(AppContext.BaseDirectory, "Data");
        Console.WriteLine($"Дата запуску: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
        Console.WriteLine($"Файл бази даних: {databasePath}");

        await using var context = GameOverContextFactory.Create(databasePath);

        PrintStep(1, "Створення бази даних із міграції EF Core (EnsureDeleted + Migrate)");

        await context.Database.EnsureDeletedAsync();
        try
        {
            await context.Database.MigrateAsync();
        }
        catch (InvalidOperationException ex)
        {
            WriteColored("Не вдалося застосувати міграції. Спершу виконайте Add-Migration у Package Manager Console.", ConsoleColor.Red);
            WriteColored(ex.Message, ConsoleColor.Red);
            return;
        }

        var migrations = (await context.Database.GetAppliedMigrationsAsync()).ToList();
        PrintOk($"Застосовані міграції: {string.Join(", ", migrations)}");

        var tables = await context.Database
            .SqlQueryRaw<string>("SELECT name AS Value FROM sqlite_master WHERE type = 'table' AND name NOT LIKE 'sqlite%' ORDER BY name")
            .ToListAsync();
        Console.WriteLine($"Таблиці в базі даних ({tables.Count}):");
        foreach (var table in tables)
        {
            Console.WriteLine($"   {table}");
        }

        Pause();

        var productService = new RepositoryCrudService<ProductModel>(
            new ProductRepository(context), Path.Combine(exportFolder, "products_lab3.json"));
        var customerService = new RepositoryCrudService<CustomerModel>(
            new CustomerRepository(context), Path.Combine(exportFolder, "customers_lab3.json"));
        var orderService = new RepositoryCrudService<OrderModel>(
            new OrderRepository(context), Path.Combine(exportFolder, "orders_lab3.json"));

        PrintStep(2, $"CREATE: {ProductsCount} товарів (TPT: Products + VideoGames / GameConsoles / PcComponents)");

        for (int i = 0; i < ProductsCount; i++)
        {
            Product product = (i % 3) switch
            {
                0 => VideoGame.CreateNew(),
                1 => GameConsole.CreateNew(),
                _ => PcComponent.CreateNew()
            };

            await productService.CreateAsync(product.ToModel());
        }

        var products = (await productService.ReadAllAsync()).ToList();
        PrintOk($"Таблиця Products: {products.Count} записів");
        Console.WriteLine($"   VideoGames: {await context.VideoGames.CountAsync()}, " +
                          $"GameConsoles: {await context.GameConsoles.CountAsync()}, " +
                          $"PcComponents: {await context.PcComponents.CountAsync()}, " +
                          $"PriceHistory: {await context.PriceHistory.CountAsync()}");
        Console.WriteLine();
        PrintModelsTable(products.Take(8));

        bool duplicate = await productService.CreateAsync(products[0]);
        Console.WriteLine($"Повторне додавання товару з тим самим PublicId: {duplicate}");
        Pause();

        PrintStep(3, $"CREATE: {CustomersCount} покупців зі списками бажань (багато-до-багатьох через WishlistItems)");

        for (int i = 0; i < CustomersCount; i++)
        {
            var customer = Customer.CreateNew().ToModel();
            foreach (var product in products.OrderBy(_ => Random.Shared.Next()).Take(Random.Shared.Next(1, 4)))
            {
                customer.WishlistItems.Add(new WishlistItemModel
                {
                    ProductId = product.Id,
                    AddedAt = DateTime.Now.AddDays(-Random.Shared.Next(1, 60))
                });
            }

            await customerService.CreateAsync(customer);
        }

        var customers = (await customerService.ReadAllAsync()).ToList();
        PrintOk($"Таблиця Customers: {customers.Count} записів, WishlistItems: {await context.WishlistItems.CountAsync()}");
        foreach (var customer in customers.Take(5))
        {
            Console.WriteLine($"   #{customer.Id} {customer.FirstName} {customer.LastName}, {customer.Email}, " +
                              $"баланс {customer.Balance.ToUah()}, у списку бажань: {customer.WishlistItems.Count}");
        }

        Pause();

        PrintStep(4, $"CREATE: {OrdersCount} замовлень (1:n Customer → Orders, m:n через OrderItems, 1:1 Order → Payment)");

        for (int i = 0; i < OrdersCount; i++)
        {
            var buyer = customers[Random.Shared.Next(customers.Count)];
            var status = (OrderStatus)Random.Shared.Next(0, 3);
            var order = new OrderModel
            {
                CustomerId = buyer.Id,
                Status = status,
                CreatedAt = DateTime.Now.AddDays(-Random.Shared.Next(0, 90))
            };

            foreach (var product in products.OrderBy(_ => Random.Shared.Next()).Take(Random.Shared.Next(1, 5)))
            {
                order.Items.Add(new OrderItemModel
                {
                    ProductId = product.Id,
                    Quantity = Random.Shared.Next(1, 3),
                    UnitPrice = product.Price
                });
            }

            order.TotalAmount = order.Items.Sum(item => item.UnitPrice * item.Quantity);

            if (status == OrderStatus.Paid)
            {
                order.Payment = new PaymentModel
                {
                    Amount = order.TotalAmount,
                    Method = PaymentMethods[Random.Shared.Next(PaymentMethods.Length)],
                    PaidAt = order.CreatedAt.AddMinutes(Random.Shared.Next(1, 120))
                };
            }

            await orderService.CreateAsync(order);
        }

        var orders = (await orderService.ReadAllAsync()).ToList();
        PrintOk($"Таблиця Orders: {orders.Count} записів, OrderItems: {await context.OrderItems.CountAsync()}, " +
                $"Payments: {await context.Payments.CountAsync()}");
        foreach (var order in orders.Take(6))
        {
            Console.WriteLine($"   {FormatOrder(order)}");
        }

        Pause();

        PrintStep(5, $"READ: ReadAsync за Guid і посторінкове читання ReadAllAsync(page, {PageSize})");

        var someProduct = products[Random.Shared.Next(products.Count)];
        var found = await productService.ReadAsync(someProduct.PublicId);
        PrintOk($"ReadAsync({found.PublicId}): {found.GetCategory()} «{found.Title}», {found.Price.ToUah()}");

        try
        {
            await productService.ReadAsync(Guid.NewGuid());
        }
        catch (KeyNotFoundException ex)
        {
            PrintError(ex.Message);
        }

        int totalProducts = await productService.CountAsync();
        int totalPages = (int)Math.Ceiling(totalProducts / (double)PageSize);
        foreach (int page in new[] { 1, 2, totalPages })
        {
            Console.WriteLine($"Сторінка {page} з {totalPages}:");
            PrintModelsTable(await productService.ReadAllAsync(page, PageSize));
        }

        Pause();

        PrintStep(6, "UPDATE: знижка на товар (нова ціна + запис у PriceHistory) і поповнення балансу покупця");

        var discounted = await productService.ReadAsync(someProduct.PublicId);
        decimal oldPrice = discounted.Price;
        discounted.Price = Math.Round(oldPrice * 0.8m, 2);
        discounted.PriceHistory.Add(new PriceRecordModel { Price = discounted.Price, ChangedAt = DateTime.Now });

        bool productUpdated = await productService.UpdateAsync(discounted);
        var afterUpdate = await productService.ReadAsync(someProduct.PublicId);
        PrintOk($"UpdateAsync: {productUpdated}. «{afterUpdate.Title}»: {oldPrice.ToUah()} → {afterUpdate.Price.ToUah()}");
        Console.WriteLine("   Історія цін у таблиці PriceHistory: " +
                          string.Join(" → ", afterUpdate.PriceHistory.OrderBy(r => r.Id).Select(r => r.Price.ToString("N2"))));

        var customerToUpdate = await customerService.ReadAsync(customers[0].PublicId);
        decimal oldBalance = customerToUpdate.Balance;
        customerToUpdate.Balance += 1000m;
        bool customerUpdated = await customerService.UpdateAsync(customerToUpdate);
        var customerAfter = await customerService.ReadAsync(customers[0].PublicId);
        PrintOk($"UpdateAsync: {customerUpdated}. Баланс {customerAfter.FirstName} {customerAfter.LastName}: " +
                $"{oldBalance.ToUah()} → {customerAfter.Balance.ToUah()}");

        bool missingUpdated = await productService.UpdateAsync(VideoGame.CreateNew().ToModel());
        Console.WriteLine($"   UpdateAsync для товару, якого немає в базі: {missingUpdated}");
        Pause();

        PrintStep(7, "REMOVE: видалення замовлення (каскадно видаляються OrderItems і Payment) та товару");

        var orderToRemove = orders.FirstOrDefault(o => o.Payment is not null) ?? orders[0];
        int itemsBefore = await context.OrderItems.CountAsync();
        int paymentsBefore = await context.Payments.CountAsync();

        bool orderRemoved = await orderService.RemoveAsync(orderToRemove);

        PrintOk($"RemoveAsync(замовлення #{orderToRemove.Id}): {orderRemoved}");
        Console.WriteLine($"   Orders: {orders.Count} → {await context.Orders.CountAsync()}, " +
                          $"OrderItems: {itemsBefore} → {await context.OrderItems.CountAsync()}, " +
                          $"Payments: {paymentsBefore} → {await context.Payments.CountAsync()}");

        var unusedProductId = await context.Products
            .Where(p => !p.OrderItems.Any())
            .Select(p => p.PublicId)
            .FirstOrDefaultAsync();

        if (unusedProductId != Guid.Empty)
        {
            var productToRemove = await productService.ReadAsync(unusedProductId);
            bool productRemoved = await productService.RemoveAsync(productToRemove);
            PrintOk($"RemoveAsync(«{productToRemove.Title}»): {productRemoved}. Товарів у базі: {await productService.CountAsync()}");
        }

        bool removedAgain = await orderService.RemoveAsync(orderToRemove);
        Console.WriteLine($"   Повторне видалення того самого замовлення: {removedAgain}");
        Pause();

        PrintStep(8, "Зв'язки між таблицями (Include / ThenInclude) і запит до TPT-ієрархії");

        var topCustomer = await context.Customers.AsNoTracking()
            .Include(c => c.Orders).ThenInclude(o => o.Payment)
            .OrderByDescending(c => c.Orders.Count)
            .FirstAsync();

        Console.WriteLine($"Один-до-багатьох (Customers → Orders): {topCustomer.FirstName} {topCustomer.LastName} " +
                          $"має {topCustomer.Orders.Count} замовлень");
        foreach (var order in topCustomer.Orders.OrderBy(o => o.Id))
        {
            string payment = order.Payment is null
                ? "немає"
                : $"{order.Payment.Method}, {order.Payment.PaidAt:dd.MM.yyyy HH:mm}";
            Console.WriteLine($"   #{order.Id}: {order.TotalAmount.ToUah()}, {Order.StatusToText(order.Status)}, " +
                              $"оплата (1:1 Payments): {payment}");
        }

        var biggestOrder = await context.Orders.AsNoTracking()
            .Include(o => o.Items).ThenInclude(i => i.Product)
            .OrderByDescending(o => o.Items.Count)
            .FirstAsync();

        Console.WriteLine();
        Console.WriteLine($"Багато-до-багатьох (Orders ↔ Products через OrderItems): замовлення #{biggestOrder.Id}");
        foreach (var item in biggestOrder.Items)
        {
            Console.WriteLine($"   {item.Product!.GetCategory(),-13} {item.Product.Title,-34} × {item.Quantity}  по {item.UnitPrice.ToUah()}");
        }

        var wishedProduct = await context.Products.AsNoTracking()
            .Include(p => p.WishlistItems).ThenInclude(w => w.Customer)
            .OrderByDescending(p => p.WishlistItems.Count)
            .FirstAsync();

        Console.WriteLine();
        Console.WriteLine($"Багато-до-багатьох (Customers ↔ Products через WishlistItems): «{wishedProduct.Title}» " +
                          $"у списку бажань у {wishedProduct.WishlistItems.Count} покупців: " +
                          string.Join(", ", wishedProduct.WishlistItems.Select(w => $"{w.Customer!.FirstName} {w.Customer.LastName}")));

        var adultGames = context.VideoGames.Where(g => g.AgeRating >= 16);
        Console.WriteLine();
        Console.WriteLine("Таблиця на тип (TPT): запит до VideoGames об'єднує таблиці Products і VideoGames:");
        WriteColored(adultGames.ToQueryString(), ConsoleColor.DarkGray);
        Console.WriteLine($"   Ігор із рейтингом 16+: {await adultGames.CountAsync()}");
        Pause();

        PrintStep(9, "SaveAsync: експорт даних із бази у JSON і підсумок по таблицях");

        bool productsSaved = await productService.SaveAsync();
        bool customersSaved = await customerService.SaveAsync();
        bool ordersSaved = await orderService.SaveAsync();
        PrintOk($"SaveAsync — товари: {productsSaved}, покупці: {customersSaved}, замовлення: {ordersSaved}");
        foreach (var path in new[] { productService.FilePath, customerService.FilePath, orderService.FilePath })
        {
            Console.WriteLine($"   {path}");
        }

        Console.WriteLine();
        Console.WriteLine("Кількість записів у таблицях бази даних:");
        var counts = new (string Table, int Count)[]
        {
            ("Products", await context.Products.CountAsync()),
            ("VideoGames", await context.VideoGames.CountAsync()),
            ("GameConsoles", await context.GameConsoles.CountAsync()),
            ("PcComponents", await context.PcComponents.CountAsync()),
            ("PriceHistory", await context.PriceHistory.CountAsync()),
            ("Customers", await context.Customers.CountAsync()),
            ("WishlistItems", await context.WishlistItems.CountAsync()),
            ("Orders", await context.Orders.CountAsync()),
            ("OrderItems", await context.OrderItems.CountAsync()),
            ("Payments", await context.Payments.CountAsync())
        };

        foreach (var (table, count) in counts)
        {
            Console.WriteLine($"   {table,-15}{count,6}");
        }

        Pause();

        PrintStep(10, "ДОДАТКОВЕ ЗАВДАННЯ: репозиторій для MongoDB (проєкт GameOver.Nosql)");

        var finalProducts = (await productService.ReadAllAsync()).ToList();
        var finalCustomers = (await customerService.ReadAllAsync()).ToList();
        var finalOrders = (await orderService.ReadAllAsync()).ToList();
        await Lab3NosqlDemo.RunAsync(finalProducts, finalCustomers, finalOrders);

        Console.WriteLine();
        PrintTitle("Роботу програми завершено успішно");
    }

    private static string FormatOrder(OrderModel order)
    {
        string customer = order.Customer is null ? "—" : $"{order.Customer.FirstName} {order.Customer.LastName}";
        string payment = order.Payment is null ? "—" : order.Payment.Method;
        return $"#{order.Id} {customer,-22} позицій: {order.Items.Count}, сума: {order.TotalAmount.ToUah(),14}, " +
               $"статус: {Order.StatusToText(order.Status),-9} оплата: {payment}";
    }

    public static void PrintModelsTable(IEnumerable<ProductModel> products)
    {
        string header = $"   {"Id",-5}{"PublicId",-10}{"Категорія",-14}{"Назва",-34}{"Ціна, грн",13}{"Склад",7}";
        WriteColored(header, ConsoleColor.Cyan);
        WriteColored("   " + new string('─', header.Length - 3), ConsoleColor.Cyan);

        foreach (var product in products)
        {
            Console.WriteLine($"   {product.Id,-5}{product.PublicId.ToString()[..8],-10}{product.GetCategory(),-14}" +
                              $"{product.Title,-34}{product.Price,13:N2}{product.StockQuantity,7}");
        }

        Console.WriteLine();
    }
}
