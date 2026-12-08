using GameOver.Common.Extensions;
using GameOver.Common.Models;
using GameOver.Common.Services;
using static ConsoleUi;

public static class Lab1Demo
{
    public static void Run()
    {
        PrintTitle($"ЛАБОРАТОРНА РОБОТА №1  |  Магазин «{Product.StoreName}»: ігри, консолі, комплектуючі");
        Console.WriteLine($"Дата запуску: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
        Console.WriteLine("Демонстрація роботи дженерік CRUD-сервісу CrudService<T>.");

        PrintStep(1, "CREATE: створюємо CrudService<Product> і додаємо товари");

        var productService = new CrudService<Product>();

        var cyberpunk = new VideoGame("Cyberpunk 2077", "CD PROJEKT RED", 1199m, 50,
            new DateTime(2020, 12, 10), "RPG", "PC", 18, true);
        var eldenRing = new VideoGame("Elden Ring", "Bandai Namco", 1899m, 12,
            new DateTime(2022, 2, 25), "Action RPG", "PS5", 16, false);
        var ps5 = new GameConsole("PlayStation 5 Slim", "Sony", 21999m, 5,
            new DateTime(2023, 11, 10), "PS5", 1000, true);
        var rtx = new PcComponent("GeForce RTX 4070 Super", "NVIDIA", 27999m, 3,
            new DateTime(2024, 1, 17), "Відеокарта", 36, 220);
        var randomGame = VideoGame.CreateNew();

        Product[] newProducts = { cyberpunk, eldenRing, ps5, rtx, randomGame };
        foreach (var product in newProducts)
        {
            product.PriceChanged += OnPriceChanged;
            productService.Create(product);
            PrintOk($"Додано: {product.ToShortInfo()}");
        }

        Console.WriteLine($"Кількість товарів у сервісі: {productService.Count}");

        Console.WriteLine();
        Console.WriteLine("Спроба додати той самий товар ще раз:");
        try
        {
            productService.Create(ps5);
        }
        catch (InvalidOperationException ex)
        {
            PrintError(ex.Message);
        }

        Pause();

        PrintStep(2, "READ ALL: виводимо всі товари із сервісу");
        PrintProductsTable(productService.ReadAll());
        Pause();

        PrintStep(3, "READ: шукаємо товар за Id");

        Console.WriteLine($"Шукаємо Id = {rtx.Id}");
        var foundProduct = productService.Read(rtx.Id);
        PrintOk($"Знайдено: {foundProduct.GetInfo()}");

        Console.WriteLine();
        var unknownId = Guid.NewGuid();
        Console.WriteLine($"Шукаємо неіснуючий Id = {unknownId}");
        try
        {
            productService.Read(unknownId);
        }
        catch (KeyNotFoundException ex)
        {
            PrintError(ex.Message);
        }

        Pause();

        PrintStep(4, "UPDATE: замінюємо Cyberpunk 2077 на Ultimate Edition (новий об'єкт з тим самим Id)");

        Console.WriteLine($"До оновлення:    {productService.Read(cyberpunk.Id).GetInfo()}");

        var cyberpunkUltimate = new VideoGame("Cyberpunk 2077: Ultimate Edition", "CD PROJEKT RED", 1699m, 40,
            new DateTime(2023, 12, 5), "RPG", "PC", 18, true)
        {
            Id = cyberpunk.Id
        };
        cyberpunkUltimate.PriceChanged += OnPriceChanged;
        productService.Update(cyberpunkUltimate);
        cyberpunk = cyberpunkUltimate;

        Console.WriteLine($"Після оновлення: {productService.Read(cyberpunk.Id).GetInfo()}");
        PrintOk("Дані оновлено.");
        Pause();

        PrintStep(5, "REMOVE: видаляємо випадково згенеровану гру");

        Console.WriteLine($"Видаляємо: {randomGame.ToShortInfo()}");
        productService.Remove(randomGame);
        PrintOk($"Видалено. Тепер у сервісі {productService.Count} товари(ів).");

        Console.WriteLine("Пробуємо прочитати видалений товар:");
        try
        {
            productService.Read(randomGame.Id);
        }
        catch (KeyNotFoundException ex)
        {
            PrintError(ex.Message);
        }

        Console.WriteLine();
        Console.WriteLine("Список після видалення:");
        PrintProductsTable(productService.ReadAll());
        Pause();

        PrintStep(6, "Методи, події (делегати) та методи розширення");

        Console.WriteLine("Знижка 30% на Cyberpunk (метод ApplyDiscount → подія PriceChanged):");
        cyberpunk.ApplyDiscount(30);

        Console.WriteLine();
        Console.WriteLine("Ціна відеокарти коливається (метод ChangePrice → подія PriceChanged):");
        rtx.ChangePrice(26499m);
        rtx.ChangePrice(25999m);
        rtx.ChangePrice(27499m);

        Console.WriteLine();
        Console.WriteLine("Історія цін і методи розширення GetLowestPrice() / IsOnSale():");
        foreach (var product in productService.ReadAll())
        {
            string history = string.Join(" → ", product.PriceHistory.Select(p => p.ToString("F0")));
            string sale = product.IsOnSale() ? "ЗНИЖКА" : "без знижки";
            Console.WriteLine($"   {product.Title,-34} історія: {history}");
            Console.WriteLine($"   {"",-34} мінімум: {product.GetLowestPrice().ToUah()}, зараз: {sale}");
        }

        Console.WriteLine();
        Console.WriteLine("Інші методи класів:");
        Console.WriteLine($"   PS5 Slim запустить «{eldenRing.Title}» ({eldenRing.Platform})? {YesNo(ps5.CanRun(eldenRing))}");
        Console.WriteLine($"   PS5 Slim запустить «{cyberpunk.Title}» ({cyberpunk.Platform})? {YesNo(ps5.CanRun(cyberpunk))}");
        Console.WriteLine($"   «{eldenRing.Title}» можна 14-річному гравцю? {YesNo(eldenRing.IsAllowedForAge(14))}");
        Console.WriteLine($"   {rtx.Title} при 4 год/день і тарифі 4,32 грн/кВт·год: " +
                          $"{rtx.EstimateMonthlyEnergyCost(4, 4.32m).ToUah()} на місяць");

        Console.WriteLine();
        Console.WriteLine($"Вартість усіх товарів на складі (TotalStockValue): {productService.ReadAll().TotalStockValue().ToUah()}");

        Console.WriteLine();
        Console.WriteLine("Пошук через Find(лямбда-вираз → делегат Func<T, bool>):");
        Console.WriteLine("   Товари дешевші за 2000 грн:");
        foreach (var product in productService.Find(p => p.Price < 2000))
        {
            Console.WriteLine($"      {product.ToShortInfo()}");
        }
        Console.WriteLine("   Ігри для PS5:");
        foreach (var product in productService.Find(p => p is VideoGame { Platform: "PS5" }))
        {
            Console.WriteLine($"      {product.ToShortInfo()}");
        }

        Pause();

        PrintStep(7, "CrudService<Customer>: покупці та подія BalanceChanged");

        Console.WriteLine($"Мінімальне поповнення (статичне поле Customer.MinTopUp): {Customer.MinTopUp.ToUah()}");

        var customerService = new CrudService<Customer>();
        var oleh = new Customer("Олег", "Бондар", "oleh.bondar@example.com", 500m);
        var iryna = new Customer("Ірина", "Савчук", "iryna.savchuk@example.com", 30000m);

        foreach (var customer in new[] { oleh, iryna })
        {
            customer.BalanceChanged += (c, oldBalance, newBalance) =>
                PrintInfo($"[Подія BalanceChanged] {c.FullName}: {oldBalance.ToUah()} → {newBalance.ToUah()}");
            customerService.Create(customer);
            PrintOk($"Додано: {customer.GetInfo()}");
        }

        Console.WriteLine();
        Console.WriteLine("Олег поповнює баланс на 3000 грн:");
        oleh.TopUp(3000m);

        Console.WriteLine("Олег пробує поповнити баланс на 20 грн:");
        try
        {
            oleh.TopUp(20m);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            PrintError(ex.Message.Split(" (Parameter")[0]);
        }

        Pause();

        PrintStep(8, "CrudService<Order>: замовлення, події ItemAdded / StatusChanged");

        var orderService = new CrudService<Order>();

        Order CreateOrder(Customer customer)
        {
            var order = new Order(customer);
            order.ItemAdded += (sender, product) =>
                PrintInfo($"[Подія ItemAdded] у кошик додано «{product.Title}» за {product.Price.ToUah()}");
            order.StatusChanged += o =>
                PrintWarning($"[Подія StatusChanged] {o.GetInfo()}");
            orderService.Create(order);
            return order;
        }

        Console.WriteLine("Замовлення №1 (Олег): Cyberpunk + Elden Ring");
        var order1 = CreateOrder(oleh);
        order1.AddProduct(cyberpunk);
        order1.AddProduct(eldenRing);
        order1.Pay(oleh);

        Console.WriteLine();
        Console.WriteLine("Замовлення №2 (Олег): відеокарта — грошей не вистачить");
        var order2 = CreateOrder(oleh);
        order2.AddProduct(rtx);
        try
        {
            order2.Pay(oleh);
        }
        catch (InvalidOperationException ex)
        {
            PrintError(ex.Message);
        }

        Console.WriteLine("Скасовуємо замовлення №2 (Cancel отримує метод productService.Read як делегат Func<Guid, Product>):");
        order2.Cancel(productService.Read);
        Console.WriteLine($"   Відеокарта повернулась на склад, залишок: {rtx.StockQuantity} шт.");

        Console.WriteLine();
        Console.WriteLine("Замовлення №3 (Ірина): PS5 Slim + Elden Ring");
        var order3 = CreateOrder(iryna);
        order3.AddProduct(ps5);
        order3.AddProduct(eldenRing);
        order3.Pay(iryna);

        Console.WriteLine();
        Console.WriteLine("Усі замовлення (ReadAll):");
        foreach (var order in orderService.ReadAll())
        {
            Console.WriteLine($"   {order.GetInfo()}");
        }

        Console.WriteLine();
        Console.WriteLine("Усі покупці (ReadAll):");
        foreach (var customer in customerService.ReadAll())
        {
            Console.WriteLine($"   {customer.GetInfo()}");
        }

        Pause();

        PrintStep(9, "ДОДАТКОВЕ ЗАВДАННЯ: збереження у файл (Save) і завантаження (Load)");

        string dataFolder = Path.Combine(AppContext.BaseDirectory, "Data");
        string productsFile = Path.Combine(dataFolder, "products.json");
        string customersFile = Path.Combine(dataFolder, "customers.json");
        string ordersFile = Path.Combine(dataFolder, "orders.json");

        productService.Save(productsFile);
        customerService.Save(customersFile);
        orderService.Save(ordersFile);
        PrintOk($"Товари збережено:     {productsFile}");
        PrintOk($"Покупців збережено:   {customersFile}");
        PrintOk($"Замовлення збережено: {ordersFile}");

        Console.WriteLine();
        Console.WriteLine("Початок файлу products.json:");
        foreach (var line in File.ReadLines(productsFile).Take(16))
        {
            WriteColored($"   {line}", ConsoleColor.DarkGray);
        }
        WriteColored("   ...", ConsoleColor.DarkGray);

        Pause();

        Console.WriteLine("Створюємо НОВИЙ порожній сервіс і завантажуємо в нього товари з файлу:");
        var loadedProducts = new CrudService<Product>();
        Console.WriteLine($"   До Load:    {loadedProducts.Count} товарів");
        loadedProducts.Load(productsFile);
        Console.WriteLine($"   Після Load: {loadedProducts.Count} товари(ів)");
        PrintProductsTable(loadedProducts.ReadAll());

        Console.WriteLine("Перевіряємо, що типи збереглися (поліморфна серіалізація):");
        foreach (var product in loadedProducts.ReadAll())
        {
            Console.WriteLine($"   {product.Title,-34} → {product.GetType().Name}");
        }

        var loadedOrders = new CrudService<Order>();
        loadedOrders.Load(ordersFile);
        Console.WriteLine();
        Console.WriteLine($"Завантажено замовлень: {loadedOrders.Count}");
        foreach (var order in loadedOrders.ReadAll())
        {
            Console.WriteLine($"   {order.GetInfo()}");
        }

        var loadedCustomers = new CrudService<Customer>();
        loadedCustomers.Load(customersFile);
        Console.WriteLine();
        Console.WriteLine($"Завантажено покупців: {loadedCustomers.Count}");
        foreach (var customer in loadedCustomers.ReadAll())
        {
            Console.WriteLine($"   {customer.GetInfo()}");
        }

        PrintStep(10, "Підсумок (статичний метод Product.GetCreatedCount)");
        Console.WriteLine($"Усього створено об'єктів Product за час роботи програми: {Product.GetCreatedCount()}");
        Console.WriteLine("(сюди входять і товари, створені під час завантаження з файлу)");

        Console.WriteLine();
        PrintTitle("Роботу програми завершено успішно");
    }

    private static void OnPriceChanged(Product product, decimal oldPrice, decimal newPrice)
    {
        decimal diff = newPrice - oldPrice;
        string arrow = diff < 0 ? "▼" : "▲";
        PrintInfo($"[Подія PriceChanged] {product.Title}: {oldPrice.ToUah()} → {newPrice.ToUah()} ({arrow} {Math.Abs(diff):F2})");
    }

    private static string YesNo(bool value) => value ? "так" : "ні";
}
