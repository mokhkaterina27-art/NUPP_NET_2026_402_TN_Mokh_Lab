using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace GameOver.Infrastructure;

public class GameOverContextFactory : IDesignTimeDbContextFactory<GameOverContext>
{
    public GameOverContext CreateDbContext(string[] args) => Create(DatabasePath.Resolve());

    public static GameOverContext Create(string databasePath)
    {
        string? directory = Path.GetDirectoryName(databasePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var options = new DbContextOptionsBuilder<GameOverContext>()
            .UseSqlite($"Data Source={databasePath}")
            .Options;

        return new GameOverContext(options);
    }
}
