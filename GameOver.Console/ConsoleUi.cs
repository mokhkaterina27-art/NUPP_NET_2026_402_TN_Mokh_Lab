using GameOver.Common.Models;

public static class ConsoleUi
{
    private static readonly Lock OutputLock = new();

    public static void PrintTitle(string text)
    {
        string line = new string('═', text.Length + 4);
        WriteColored(line, ConsoleColor.Cyan);
        WriteColored($"  {text}", ConsoleColor.Cyan);
        WriteColored(line, ConsoleColor.Cyan);
    }

    public static void PrintStep(int number, string text)
    {
        Console.WriteLine();
        WriteColored($"──── Крок {number}. {text} ────", ConsoleColor.Yellow);
    }

    public static void PrintOk(string text) => WriteColored($"[OK] {text}", ConsoleColor.Green);

    public static void PrintError(string text) => WriteColored($"[Помилка, як і очікувалось] {text}", ConsoleColor.Red);

    public static void PrintInfo(string text) => WriteColored($"   {text}", ConsoleColor.Magenta);

    public static void PrintWarning(string text) => WriteColored($"   {text}", ConsoleColor.DarkYellow);

    public static void WriteColored(string text, ConsoleColor color)
    {
        lock (OutputLock)
        {
            var previous = Console.ForegroundColor;
            Console.ForegroundColor = color;
            Console.WriteLine(text);
            Console.ForegroundColor = previous;
        }
    }

    public static void Pause()
    {
        if (Console.IsInputRedirected)
        {
            return;
        }

        Console.WriteLine();
        WriteColored("Натисніть будь-яку клавішу, щоб перейти далі...", ConsoleColor.DarkGray);
        Console.ReadKey(intercept: true);
    }

    public static void PrintProductsTable(IEnumerable<Product> products)
    {
        string header = $"   {"Id",-10}{"Категорія",-14}{"Назва",-34}{"Ціна, грн",13}{"Склад",7}";
        WriteColored(header, ConsoleColor.Cyan);
        WriteColored("   " + new string('─', header.Length - 3), ConsoleColor.Cyan);

        foreach (var product in products)
        {
            string shortId = product.Id.ToString()[..8];
            Console.WriteLine(
                $"   {shortId,-10}{product.GetCategory(),-14}{product.Title,-34}{product.Price,13:N2}{product.StockQuantity,7}");
        }

        Console.WriteLine();
    }
}
