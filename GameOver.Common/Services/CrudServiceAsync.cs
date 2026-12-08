using System.Collections;
using System.Collections.Concurrent;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using GameOver.Common.Interfaces;

namespace GameOver.Common.Services;

public class CrudServiceAsync<T> : ICrudServiceAsync<T>, IEnumerable<T> where T : IEntity
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
    };

    private readonly ConcurrentDictionary<Guid, Entry> _storage = new();
    private readonly SemaphoreSlim _fileLock = new(1, 1);
    private long _sequence;

    public CrudServiceAsync(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        FilePath = filePath;
    }

    public string FilePath { get; }

    public int Count => _storage.Count;

    public Task<bool> CreateAsync(T element)
    {
        ArgumentNullException.ThrowIfNull(element);

        if (element.Id == Guid.Empty)
        {
            element.Id = Guid.NewGuid();
        }

        var entry = new Entry(Interlocked.Increment(ref _sequence), element);
        return Task.FromResult(_storage.TryAdd(element.Id, entry));
    }

    public Task<T> ReadAsync(Guid id)
    {
        if (_storage.TryGetValue(id, out var entry))
        {
            return Task.FromResult(entry.Item);
        }

        return Task.FromException<T>(new KeyNotFoundException($"Елемент з Id {id} не знайдено."));
    }

    public Task<IEnumerable<T>> ReadAllAsync()
    {
        return Task.FromResult<IEnumerable<T>>(Snapshot());
    }

    public Task<IEnumerable<T>> ReadAllAsync(int page, int amount)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(page, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(amount, 1);

        var items = Snapshot()
            .Skip((page - 1) * amount)
            .Take(amount)
            .ToList();

        return Task.FromResult<IEnumerable<T>>(items);
    }

    public Task<bool> UpdateAsync(T element)
    {
        ArgumentNullException.ThrowIfNull(element);

        while (_storage.TryGetValue(element.Id, out var current))
        {
            if (_storage.TryUpdate(element.Id, current with { Item = element }, current))
            {
                return Task.FromResult(true);
            }
        }

        return Task.FromResult(false);
    }

    public Task<bool> RemoveAsync(T element)
    {
        ArgumentNullException.ThrowIfNull(element);
        return Task.FromResult(_storage.TryRemove(element.Id, out _));
    }

    public async Task<bool> SaveAsync()
    {
        await _fileLock.WaitAsync();
        try
        {
            string? directory = Path.GetDirectoryName(Path.GetFullPath(FilePath));
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            string tempPath = FilePath + ".tmp";
            await using (var stream = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None,
                             bufferSize: 4096, useAsync: true))
            {
                await JsonSerializer.SerializeAsync(stream, Snapshot(), JsonOptions);
            }

            File.Move(tempPath, FilePath, overwrite: true);
            return true;
        }
        catch (IOException)
        {
            return false;
        }
        catch (UnauthorizedAccessException)
        {
            return false;
        }
        finally
        {
            _fileLock.Release();
        }
    }

    public async Task<bool> LoadAsync()
    {
        await _fileLock.WaitAsync();
        try
        {
            if (!File.Exists(FilePath))
            {
                return false;
            }

            await using var stream = new FileStream(FilePath, FileMode.Open, FileAccess.Read, FileShare.Read,
                bufferSize: 4096, useAsync: true);
            var items = await JsonSerializer.DeserializeAsync<List<T>>(stream, JsonOptions) ?? new List<T>();

            _storage.Clear();
            foreach (var item in items)
            {
                _storage[item.Id] = new Entry(Interlocked.Increment(ref _sequence), item);
            }

            return true;
        }
        finally
        {
            _fileLock.Release();
        }
    }

    public IEnumerator<T> GetEnumerator() => Snapshot().GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private List<T> Snapshot()
    {
        return _storage.Values
            .OrderBy(entry => entry.Order)
            .Select(entry => entry.Item)
            .ToList();
    }

    private sealed record Entry(long Order, T Item);
}
