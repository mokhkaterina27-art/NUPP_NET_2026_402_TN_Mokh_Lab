namespace GameOver.Infrastructure;

public static class DatabasePath
{
    public const string FileName = "gameover.db";
    private const string SolutionFile = "GameOver.sln";

    public static string Resolve()
    {
        foreach (string start in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
        {
            var directory = new DirectoryInfo(start);
            while (directory is not null)
            {
                if (File.Exists(Path.Combine(directory.FullName, SolutionFile)))
                {
                    return Path.Combine(directory.FullName, "Database", FileName);
                }

                directory = directory.Parent;
            }
        }

        return Path.Combine(Directory.GetCurrentDirectory(), FileName);
    }
}
