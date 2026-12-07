using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using GameOver.Common.Interfaces;

namespace GameOver.Common.Services;

public class CrudService<T> : ICrudService<T> where T : IEntity
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
    };

    private readonly Dictionary<Guid, T> _storage = new();

    public int Count => _storage.Count;

    public void Create(T element)
    {
        ArgumentNullException.ThrowIfNull(element);

        if (element.Id == Guid.Empty)
        {
            element.Id = Guid.NewGuid();
        }

        if (!_storage.TryAdd(element.Id, element))
        {
            throw new InvalidOperationException($"Елемент з Id {element.Id} вже існує.");
        }
    }

    public T Read(Guid id)
    {
        if (_storage.TryGetValue(id, out var element))
        {
            return element;
        }

        throw new KeyNotFoundException($"Елемент з Id {id} не знайдено.");
    }

    public IEnumerable<T> ReadAll() => _storage.Values.ToList();

    public void Update(T element)
    {
        ArgumentNullException.ThrowIfNull(element);

        if (!_storage.ContainsKey(element.Id))
        {
            throw new KeyNotFoundException($"Неможливо оновити: елемент з Id {element.Id} не знайдено.");
        }

        _storage[element.Id] = element;
    }

    public void Remove(T element)
    {
        ArgumentNullException.ThrowIfNull(element);

        if (!_storage.Remove(element.Id))
        {
            throw new KeyNotFoundException($"Неможливо видалити: елемент з Id {element.Id} не знайдено.");
        }
    }

    public IEnumerable<T> Find(Func<T, bool> predicate) => _storage.Values.Where(predicate).ToList();

    public void Save(string filePath)
    {
        string? directory = Path.GetDirectoryName(Path.GetFullPath(filePath));
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        string json = JsonSerializer.Serialize(_storage.Values.ToList(), JsonOptions);
        File.WriteAllText(filePath, json);
    }

    public void Load(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException("Файл з даними не знайдено.", filePath);
        }

        string json = File.ReadAllText(filePath);
        var items = JsonSerializer.Deserialize<List<T>>(json, JsonOptions) ?? new List<T>();

        _storage.Clear();
        foreach (var item in items)
        {
            _storage[item.Id] = item;
        }
    }
}
