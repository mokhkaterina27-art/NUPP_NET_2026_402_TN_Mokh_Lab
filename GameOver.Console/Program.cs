using System.Text;

Console.OutputEncoding = Encoding.UTF8;

string? choice = args.Length > 0 ? args[0] : null;

if (choice is null)
{
    Console.WriteLine("Оберіть лабораторну роботу:");
    Console.WriteLine("  1 — Лабораторна робота №1 (CRUD-сервіс, модель магазину)");
    Console.WriteLine("  2 — Лабораторна робота №2 (асинхронний CRUD, паралельність, синхронізація)");
    Console.WriteLine("  3 — Лабораторна робота №3 (Entity Framework Core, SQLite, MongoDB)");
    Console.Write("Ваш вибір: ");
    choice = Console.IsInputRedirected ? "3" : Console.ReadLine();
    Console.WriteLine();
}

switch (choice?.Trim())
{
    case "1":
        Lab1Demo.Run();
        break;
    case "2":
        await Lab2Demo.RunAsync();
        break;
    default:
        await Lab3Demo.RunAsync();
        break;
}
