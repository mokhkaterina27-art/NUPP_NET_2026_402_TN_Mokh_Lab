using System.Collections.Concurrent;
using System.Diagnostics;
using GameOver.Common.Extensions;
using GameOver.Common.Models;
using GameOver.Common.Services;
using static ConsoleUi;

public static class Lab2Demo
{
    private const int ItemsCount = 1000;
    private const int PageSize = 5;

    public static async Task RunAsync()
    {
        PrintTitle($"ЛАБОРАТОРНА РОБОТА №2  |  Магазин «{Product.StoreName}»: асинхронний CRUD і паралельність");
        Console.WriteLine($"Дата запуску: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
        Console.WriteLine($"Логічних процесорів: {Environment.ProcessorCount}");

        string dataFolder = Path.Combine(AppContext.BaseDirectory, "Data");
        var productService = new CrudServiceAsync<Product>(Path.Combine(dataFolder, "products_lab2.json"));
        var customerService = new CrudServiceAsync<Customer>(Path.Combine(dataFolder, "customers_lab2.json"));
        var orderService = new CrudServiceAsync<Order>(Path.Combine(dataFolder, "orders_lab2.json"));

        PrintStep(1, $"Parallel.For: паралельно створюємо {ItemsCount} товарів через CreateNew()");

        var threadIds = new ConcurrentDictionary<int, byte>();
        int rejected = 0;
        var stopwatch = Stopwatch.StartNew();

        Parallel.For(0, ItemsCount, i =>
        {
            threadIds.TryAdd(Environment.CurrentManagedThreadId, 0);

            Product product = (i % 3) switch
            {
                0 => VideoGame.CreateNew(),
                1 => GameConsole.CreateNew(),
                _ => PcComponent.CreateNew()
            };

            if (!productService.CreateAsync(product).GetAwaiter().GetResult())
            {
                Interlocked.Increment(ref rejected);
            }
        });

        stopwatch.Stop();
        PrintOk($"Створено товарів: {productService.Count} за {stopwatch.ElapsedMilliseconds} мс");
        Console.WriteLine($"   Задіяно потоків: {threadIds.Count}, відхилено (дублікати Id): {rejected}");
        Console.WriteLine($"   Ігор: {productService.OfType<VideoGame>().Count()}, " +
                          $"консолей: {productService.OfType<GameConsole>().Count()}, " +
                          $"комплектуючих: {productService.OfType<PcComponent>().Count()}");
        Console.WriteLine();
        Console.WriteLine("Перші 5 створених товарів:");
        PrintProductsTable(productService.Take(5));
        Pause();

        PrintStep(2, $"Parallel.ForEachAsync: паралельно створюємо {ItemsCount} покупців і {ItemsCount} замовлень");

        stopwatch.Restart();
        await Parallel.ForEachAsync(Enumerable.Range(0, ItemsCount), async (_, _) =>
        {
            await customerService.CreateAsync(Customer.CreateNew());
        });

        var customerIds = customerService.Select(c => c.Id).ToArray();
        await Parallel.ForEachAsync(Enumerable.Range(0, ItemsCount), async (_, _) =>
        {
            var order = Order.CreateNew();
            order.CustomerId = customerIds[Random.Shared.Next(customerIds.Length)];
            await orderService.CreateAsync(order);
        });

        stopwatch.Stop();
        PrintOk($"Створено покупців: {customerService.Count}, замовлень: {orderService.Count} за {stopwatch.ElapsedMilliseconds} мс");
        Console.WriteLine();
        Console.WriteLine("Перші 3 покупці:");
        foreach (var customer in customerService.Take(3))
        {
            Console.WriteLine($"   {customer.GetInfo()}");
        }

        Console.WriteLine("Перші 3 замовлення:");
        foreach (var order in orderService.Take(3))
        {
            Console.WriteLine($"   {order.GetInfo()}");
        }

        Pause();

        PrintStep(3, "LINQ: мінімальні, максимальні та середні значення числових властивостей");

        var products = (await productService.ReadAllAsync()).ToList();
        var games = products.OfType<VideoGame>().ToList();
        var consoles = products.OfType<GameConsole>().ToList();
        var components = products.OfType<PcComponent>().ToList();
        var customers = (await customerService.ReadAllAsync()).ToList();
        var orders = (await orderService.ReadAllAsync()).ToList();

        PrintStatsHeader();
        PrintStats("Товари: ціна, грн", products.Select(p => (double)p.Price));
        PrintStats("Товари: залишок на складі, шт.", products.Select(p => (double)p.StockQuantity));
        PrintStats("Ігри: віковий рейтинг", games.Select(g => (double)g.AgeRating));
        PrintStats("Ігри: ціна, грн", games.Select(g => (double)g.Price));
        PrintStats("Консолі: пам'ять, ГБ", consoles.Select(c => (double)c.StorageGb));
        PrintStats("Консолі: ціна, грн", consoles.Select(c => (double)c.Price));
        PrintStats("Комплектуючі: споживання, Вт", components.Select(c => (double)c.PowerWatts));
        PrintStats("Комплектуючі: гарантія, міс.", components.Select(c => (double)c.WarrantyMonths));
        PrintStats("Покупці: баланс, грн", customers.Select(c => (double)c.Balance));
        PrintStats("Покупці: бонусні бали", customers.Select(c => (double)c.BonusPoints));
        PrintStats("Замовлення: сума, грн", orders.Select(o => (double)o.TotalAmount));
        PrintStats("Замовлення: кількість товарів", orders.Select(o => (double)o.ProductIds.Count));

        Console.WriteLine();
        Console.WriteLine("Середня ціна за категоріями (GroupBy):");
        foreach (var group in products.GroupBy(p => p.GetCategory()).OrderBy(g => g.Key))
        {
            Console.WriteLine($"   {group.Key,-14} {group.Count(),5} шт.   середня ціна: {group.Average(p => p.Price).ToUah()}");
        }

        Console.WriteLine("Замовлення за статусами:");
        foreach (var group in orders.GroupBy(o => o.Status).OrderBy(g => g.Key))
        {
            Console.WriteLine($"   {Order.StatusToText(group.Key),-10} {group.Count(),5} шт.");
        }

        Pause();

        PrintStep(4, $"Пагінація: ReadAllAsync(page, amount), по {PageSize} товарів на сторінці");

        int totalPages = (int)Math.Ceiling(productService.Count / (double)PageSize);
        foreach (int page in new[] { 1, 2, totalPages })
        {
            var pageItems = await productService.ReadAllAsync(page, PageSize);
            Console.WriteLine($"Сторінка {page} з {totalPages}:");
            PrintProductsTable(pageItems);
        }

        var emptyPage = await productService.ReadAllAsync(totalPages + 1, PageSize);
        Console.WriteLine($"Сторінка {totalPages + 1} (за межами): елементів — {emptyPage.Count()}");

        try
        {
            await productService.ReadAllAsync(0, PageSize);
        }
        catch (ArgumentOutOfRangeException)
        {
            PrintError("ReadAllAsync(0, 5): номер сторінки має починатися з 1");
        }

        Pause();

        PrintStep(5, "ReadAsync, UpdateAsync, RemoveAsync та перебір сервісу як IEnumerable<T>");

        var firstProduct = productService.First();
        var found = await productService.ReadAsync(firstProduct.Id);
        PrintOk($"ReadAsync: {found.ToShortInfo()}");

        var replacement = VideoGame.CreateNew();
        replacement.Id = firstProduct.Id;
        replacement.Title = "Тіні Карпат: Director's Cut";
        bool updated = await productService.UpdateAsync(replacement);
        PrintOk($"UpdateAsync: {updated} → {(await productService.ReadAsync(firstProduct.Id)).ToShortInfo()}");

        bool updatedMissing = await productService.UpdateAsync(VideoGame.CreateNew());
        Console.WriteLine($"   UpdateAsync для неіснуючого товару: {updatedMissing}");

        var toRemove = productService.Last();
        bool removed = await productService.RemoveAsync(toRemove);
        bool removedAgain = await productService.RemoveAsync(toRemove);
        PrintOk($"RemoveAsync: {removed}, повторне видалення: {removedAgain}. Товарів тепер: {productService.Count}");

        try
        {
            await productService.ReadAsync(toRemove.Id);
        }
        catch (KeyNotFoundException ex)
        {
            PrintError(ex.Message);
        }

        int expensiveCount = productService.Where(p => p.Price > 50000).Count();
        decimal stockValue = productService.TotalStockValue();
        Console.WriteLine($"   foreach / LINQ прямо по сервісу: товарів дорожчих за 50 000 грн — {expensiveCount}");
        Console.WriteLine($"   Вартість усього складу: {stockValue.ToUah()}");
        Pause();

        PrintStep(6, "SaveAsync: збереження у файл (5 одночасних викликів, захист через SemaphoreSlim)");

        stopwatch.Restart();
        bool[] saveResults = await Task.WhenAll(Enumerable.Range(0, 5).Select(_ => productService.SaveAsync()));
        stopwatch.Stop();
        PrintOk($"Результати 5 паралельних SaveAsync: {string.Join(", ", saveResults)} ({stopwatch.ElapsedMilliseconds} мс)");

        bool customersSaved = await customerService.SaveAsync();
        bool ordersSaved = await orderService.SaveAsync();
        PrintOk($"Покупці збережені: {customersSaved}, замовлення збережені: {ordersSaved}");

        foreach (var path in new[] { productService.FilePath, customerService.FilePath, orderService.FilePath })
        {
            Console.WriteLine($"   {path} ({new FileInfo(path).Length / 1024} КБ)");
        }

        var loadedProducts = new CrudServiceAsync<Product>(productService.FilePath);
        await loadedProducts.LoadAsync();
        PrintOk($"Перевірка: новий сервіс завантажив з файлу {loadedProducts.Count} товарів " +
                $"(ігор: {loadedProducts.OfType<VideoGame>().Count()}, консолей: {loadedProducts.OfType<GameConsole>().Count()}, " +
                $"комплектуючих: {loadedProducts.OfType<PcComponent>().Count()})");
        Pause();

        PrintStep(7, "Примітиви синхронізації: lock, Interlocked");
        SyncPrimitivesDemo.RunLockAndInterlocked();
        Pause();

        PrintStep(8, "Примітиви синхронізації: Semaphore (3 каси на 8 покупців)");
        SyncPrimitivesDemo.RunSemaphore();
        Pause();

        PrintStep(9, "Примітиви синхронізації: AutoResetEvent та ManualResetEventSlim");
        SyncPrimitivesDemo.RunAutoResetEvent();
        Console.WriteLine();
        SyncPrimitivesDemo.RunManualResetEvent();

        Console.WriteLine();
        Console.WriteLine($"Усього створено об'єктів Product за час роботи: {Product.GetCreatedCount()} " +
                          "(рахується через Interlocked.Increment)");
        Console.WriteLine();
        PrintTitle("Роботу програми завершено успішно");
    }

    private static void PrintStatsHeader()
    {
        string header = $"   {"Показник",-34}{"Мін",12}{"Макс",12}{"Середнє",12}";
        WriteColored(header, ConsoleColor.Cyan);
        WriteColored("   " + new string('─', header.Length - 3), ConsoleColor.Cyan);
    }

    private static void PrintStats(string name, IEnumerable<double> values)
    {
        var list = values.ToList();
        if (list.Count == 0)
        {
            Console.WriteLine($"   {name,-34}{"—",12}{"—",12}{"—",12}");
            return;
        }

        Console.WriteLine($"   {name,-34}{list.Min(),12:N2}{list.Max(),12:N2}{list.Average(),12:N2}");
    }
}
