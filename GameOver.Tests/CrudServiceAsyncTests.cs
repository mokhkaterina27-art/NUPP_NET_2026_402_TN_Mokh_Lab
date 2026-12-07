using GameOver.Common.Models;
using GameOver.Common.Services;
namespace GameOver.Tests;
public class CrudServiceAsyncTests : IDisposable
{
    private readonly string _directory;
    private readonly string _filePath;

    public CrudServiceAsyncTests()
    {
        _directory = Path.Combine(Path.GetTempPath(), "GameOverTests", Guid.NewGuid().ToString("N"));
        _filePath = Path.Combine(_directory, "products.json");
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    private CrudServiceAsync<Product> CreateService() => new(_filePath);

    private static async Task<List<Product>> FillAsync(CrudServiceAsync<Product> service, int count)
    {
        var items = new List<Product>();
        for (int i = 0; i < count; i++)
        {
            Product product = (i % 3) switch
            {
                0 => VideoGame.CreateNew(), 1 => GameConsole.CreateNew(),_ => PcComponent.CreateNew()
            };
            await service.CreateAsync(product);
            items.Add(product);
        }

        return items;
    }

    [Fact]
    public void Constructor_EmptyPath_Throws()
    {
        Assert.Throws<ArgumentException>(() => new CrudServiceAsync<Product>(" "));
    }

    [Fact]
    public async Task CreateAsync_NewElement_ReturnsTrueAndElementCanBeRead()
    {
        var service = CreateService();
        var game = VideoGame.CreateNew();

        bool created = await service.CreateAsync(game);

        Assert.True(created);
        Assert.Same(game, await service.ReadAsync(game.Id));
        Assert.Single(service);
    }

    [Fact]
    public async Task CreateAsync_DuplicateId_ReturnsFalse()
    {
        var service = CreateService();
        var game = VideoGame.CreateNew();
        await service.CreateAsync(game);

        bool createdAgain = await service.CreateAsync(game);

        Assert.False(createdAgain);
        Assert.Single(service);
    }

    [Fact]
    public async Task CreateAsync_EmptyId_GeneratesNewId()
    {
        var service = CreateService();
        var game = VideoGame.CreateNew();
        game.Id = Guid.Empty;

        await service.CreateAsync(game);

        Assert.NotEqual(Guid.Empty, game.Id);
    }

    [Fact]
    public async Task CreateAsync_Null_ThrowsArgumentNullException()
    {
        var service = CreateService();

        await Assert.ThrowsAsync<ArgumentNullException>(() => service.CreateAsync(null!));
    }

    [Fact]
    public async Task ReadAsync_UnknownId_ThrowsKeyNotFoundException()
    {
        var service = CreateService();

        await Assert.ThrowsAsync<KeyNotFoundException>(() => service.ReadAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task ReadAllAsync_ReturnsAllElementsInInsertionOrder()
    {
        var service = CreateService();
        var items = await FillAsync(service, 10);

        var all = (await service.ReadAllAsync()).ToList();

        Assert.Equal(items.Select(p => p.Id), all.Select(p => p.Id));
    }

    [Theory]
    [InlineData(1, 10, 10)]
    [InlineData(2, 10, 10)]
    [InlineData(3, 10, 3)]
    [InlineData(4, 10, 0)]
    [InlineData(5, 5, 3)]
    [InlineData(1, 100, 23)]
    public async Task ReadAllAsync_WithPaging_ReturnsExpectedPage(int page, int amount, int expectedCount)
    {
        var service = CreateService();
        var items = await FillAsync(service, 23);

        var pageItems = (await service.ReadAllAsync(page, amount)).ToList();

        Assert.Equal(expectedCount, pageItems.Count);
        var expectedIds = items.Skip((page - 1) * amount).Take(amount).Select(p => p.Id);
        Assert.Equal(expectedIds, pageItems.Select(p => p.Id));
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(-1, 10)]
    [InlineData(1, 0)]
    [InlineData(1, -5)]
    public async Task ReadAllAsync_InvalidPaging_ThrowsArgumentOutOfRange(int page, int amount)
    {
        var service = CreateService();

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => service.ReadAllAsync(page, amount));
    }

    [Fact]
    public async Task UpdateAsync_ExistingElement_ReplacesItAndKeepsPosition()
    {
        var service = CreateService();
        var items = await FillAsync(service, 5);
        var replacement = VideoGame.CreateNew();
        replacement.Id = items[2].Id;
        replacement.Title = "Оновлена гра";

        bool updated = await service.UpdateAsync(replacement);

        Assert.True(updated);
        Assert.Equal("Оновлена гра", (await service.ReadAsync(replacement.Id)).Title);
        Assert.Equal(replacement.Id, service.ElementAt(2).Id);
        Assert.Equal(5, service.Count);
    }

    [Fact]
    public async Task UpdateAsync_MissingElement_ReturnsFalse()
    {
        var service = CreateService();
        await FillAsync(service, 3);

        bool updated = await service.UpdateAsync(VideoGame.CreateNew());

        Assert.False(updated);
        Assert.Equal(3, service.Count);
    }

    [Fact]
    public async Task RemoveAsync_ExistingElement_ReturnsTrueAndRemovesIt()
    {
        var service = CreateService();
        var items = await FillAsync(service, 3);

        bool removed = await service.RemoveAsync(items[1]);

        Assert.True(removed);
        Assert.Equal(2, service.Count);
        await Assert.ThrowsAsync<KeyNotFoundException>(() => service.ReadAsync(items[1].Id));
    }

    [Fact]
    public async Task RemoveAsync_MissingElement_ReturnsFalse()
    {
        var service = CreateService();
        await FillAsync(service, 2);

        bool removed = await service.RemoveAsync(VideoGame.CreateNew());

        Assert.False(removed);
        Assert.Equal(2, service.Count);
    }

    [Fact]
    public async Task SaveAsync_ThenLoadAsync_RestoresElementsWithTheirTypes()
    {
        var service = CreateService();
        var items = await FillAsync(service, 9);

        bool saved = await service.SaveAsync();
        var loaded = new CrudServiceAsync<Product>(_filePath);
        bool loadedOk = await loaded.LoadAsync();

        Assert.True(saved);
        Assert.True(loadedOk);
        Assert.True(File.Exists(_filePath));
        Assert.Equal(items.Select(p => p.Id), loaded.Select(p => p.Id));
        Assert.Equal(items.Select(p => p.GetType()), loaded.Select(p => p.GetType()));
        Assert.Equal(items.Select(p => p.Price), loaded.Select(p => p.Price));
    }

    [Fact]
    public async Task SaveAsync_CalledConcurrently_AllCallsSucceedAndFileIsValid()
    {
        var service = CreateService();
        await FillAsync(service, 50);

        bool[] results = await Task.WhenAll(Enumerable.Range(0, 20).Select(_ => service.SaveAsync()));
        var loaded = new CrudServiceAsync<Product>(_filePath);
        await loaded.LoadAsync();

        Assert.All(results, result => Assert.True(result));
        Assert.Equal(50, loaded.Count);
    }

    [Fact]
    public async Task LoadAsync_FileDoesNotExist_ReturnsFalse()
    {
        var service = CreateService();

        bool loaded = await service.LoadAsync();

        Assert.False(loaded);
        Assert.Empty(service);
    }

    [Fact]
    public async Task CreateAsync_FromManyThreads_StoresEveryElement()
    {
        var service = CreateService();
        const int count = 1000;

        await Parallel.ForEachAsync(Enumerable.Range(0, count), async (_, _) =>
        {
            await service.CreateAsync(VideoGame.CreateNew());
        });

        Assert.Equal(count, service.Count);
        Assert.Equal(count, service.Select(p => p.Id).Distinct().Count());
    }

    [Fact]
    public async Task UpdateAndRemove_FromManyThreads_KeepStateConsistent()
    {
        var service = CreateService();
        var items = await FillAsync(service, 200);

        await Parallel.ForEachAsync(items, async (item, _) =>
        {
            if (item is VideoGame)
            {
                await service.RemoveAsync(item);
            }
            else
            {
                item.ChangePrice(item.Price + 1);
                await service.UpdateAsync(item);
            }
        });

        int expected = items.Count(p => p is not VideoGame);
        Assert.Equal(expected, service.Count);
        Assert.DoesNotContain(service, p => p is VideoGame);
    }

    [Fact]
    public async Task Enumerator_WhileCollectionChanges_DoesNotThrow()
    {
        var service = CreateService();
        var items = await FillAsync(service, 20);

        var exception = await Record.ExceptionAsync(async () =>
        {
            foreach (var product in service)
            {
                await service.RemoveAsync(product);
                await service.CreateAsync(VideoGame.CreateNew());
            }
        });

        Assert.Null(exception);
        Assert.Equal(items.Count, service.Count);
    }
}