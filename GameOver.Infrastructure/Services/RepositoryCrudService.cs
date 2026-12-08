using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;
using GameOver.Common.Interfaces;
using GameOver.Infrastructure.Models;
using GameOver.Infrastructure.Repositories;

namespace GameOver.Infrastructure.Services;

public class RepositoryCrudService<T> : ICrudServiceAsync<T> where T : class, IDbEntity
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
        ReferenceHandler = ReferenceHandler.IgnoreCycles
    };

    private readonly IEntityRepository<T> _repository;
    private readonly SemaphoreSlim _lock = new(1, 1);

    public RepositoryCrudService(IEntityRepository<T> repository)
        : this(repository, Path.Combine(AppContext.BaseDirectory, "Data", $"{typeof(T).Name}.json"))
    {
    }

    public RepositoryCrudService(IEntityRepository<T> repository, string filePath)
    {
        ArgumentNullException.ThrowIfNull(repository);
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        _repository = repository;
        FilePath = filePath;
    }

    public string FilePath { get; }

    public async Task<bool> CreateAsync(T element)
    {
        ArgumentNullException.ThrowIfNull(element);

        await _lock.WaitAsync();
        try
        {
            if (element.PublicId == Guid.Empty)
            {
                element.PublicId = Guid.NewGuid();
            }

            if (await _repository.GetByPublicIdAsync(element.PublicId) is not null)
            {
                return false;
            }

            await _repository.AddAsync(element);
            return true;
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<T> ReadAsync(Guid id)
    {
        await _lock.WaitAsync();
        try
        {
            return await _repository.GetByPublicIdAsync(id)
                   ?? throw new KeyNotFoundException($"Елемент з Id {id} не знайдено в базі даних.");
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<IEnumerable<T>> ReadAllAsync()
    {
        await _lock.WaitAsync();
        try
        {
            return await _repository.GetAllAsync();
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<IEnumerable<T>> ReadAllAsync(int page, int amount)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(page, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(amount, 1);

        await _lock.WaitAsync();
        try
        {
            return await _repository.GetPageAsync((page - 1) * amount, amount);
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<bool> UpdateAsync(T element)
    {
        ArgumentNullException.ThrowIfNull(element);

        await _lock.WaitAsync();
        try
        {
            var existing = await _repository.GetByPublicIdAsync(element.PublicId);
            if (existing is null)
            {
                return false;
            }

            element.Id = existing.Id;
            await _repository.Update(element);
            return true;
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<bool> RemoveAsync(T element)
    {
        ArgumentNullException.ThrowIfNull(element);

        await _lock.WaitAsync();
        try
        {
            var existing = await _repository.GetByPublicIdAsync(element.PublicId);
            if (existing is null)
            {
                return false;
            }

            await _repository.Delete(existing);
            return true;
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<bool> SaveAsync()
    {
        await _lock.WaitAsync();
        try
        {
            var items = (await _repository.GetAllAsync()).ToList();

            string? directory = Path.GetDirectoryName(Path.GetFullPath(FilePath));
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            string tempPath = FilePath + ".tmp";
            await using (var stream = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None,
                             bufferSize: 4096, useAsync: true))
            {
                await JsonSerializer.SerializeAsync(stream, items, JsonOptions);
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
            _lock.Release();
        }
    }

    public async Task<int> CountAsync()
    {
        await _lock.WaitAsync();
        try
        {
            return await _repository.CountAsync();
        }
        finally
        {
            _lock.Release();
        }
    }
}
