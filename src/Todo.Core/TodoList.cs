using System.Text.Json;

namespace Todo.Core;

/// <summary>
/// Список задач с базовыми операциями и сохранением в JSON.
/// </summary>
public class TodoList
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    private readonly List<TodoItem> _items = new();
    private int _nextId = 1;

    public IReadOnlyList<TodoItem> Items => _items;

    public int Count => _items.Count;

    /// <summary>
    /// Добавляет задачу с указанным названием и возвращает её.
    /// </summary>
    public TodoItem Add(string title)
    {
        var item = new TodoItem(_nextId++, title);
        _items.Add(item);
        return item;
    }

    /// <summary>
    /// Удаляет задачу по идентификатору.
    /// </summary>
    public bool Remove(int id)
    {
        var index = _items.FindIndex(item => item.Id == id);
        if (index < 0)
        {
            return false;
        }

        _items.RemoveAt(index);
        return true;
    }

    /// <summary>
    /// Отмечает задачу выполненной.
    /// </summary>
    public bool MarkAsDone(int id)
    {
        var item = _items.Find(item => item.Id == id);
        if (item is null)
        {
            return false;
        }

        item.MarkAsDone();
        return true;
    }

    /// <summary>
    /// Ищет задачу по идентификатору.
    /// </summary>
    public TodoItem? FindById(int id) => _items.Find(item => item.Id == id);

    /// <summary>
    /// Сохраняет список задач в JSON-файл.
    /// </summary>
    public void Save(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        var json = JsonSerializer.Serialize(_items, JsonOptions);
        var directory = Path.GetDirectoryName(Path.GetFullPath(path));
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        File.WriteAllText(path, json);
    }

    /// <summary>
    /// Загружает список задач из JSON-файла.
    /// </summary>
    public static TodoList Load(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        var json = File.ReadAllText(path);
        var items = JsonSerializer.Deserialize<List<TodoItem>>(json) ?? new List<TodoItem>();

        var list = new TodoList();
        list._items.AddRange(items);
        list._nextId = items.Count == 0 ? 1 : items.Max(item => item.Id) + 1;
        return list;
    }
}
