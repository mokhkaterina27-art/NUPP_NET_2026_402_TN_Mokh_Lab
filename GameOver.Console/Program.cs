using System.Text;

Console.OutputEncoding = Encoding.UTF8;

string? choice = args.Length > 0 ? args[0] : null;

if (choice is null)
{
    Console.WriteLine("Оберіть лабораторну роботу:");
    Console.WriteLine("  1 — Лабораторна робота №1 (CRUD-сервіс, модель магазину)");
    Console.WriteLine("  2 — Лабораторна робота №2 (асинхронний CRUD, паралельність, синхронізація)");
    Console.Write("Ваш вибір: ");
    choice = Console.IsInputRedirected ? "2" : Console.ReadLine();
    Console.WriteLine();
}

if (choice?.Trim() == "1")
{
    Lab1Demo.Run();
}
else
{
    await Lab2Demo.RunAsync();
}
