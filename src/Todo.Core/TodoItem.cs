using System.Text.Json.Serialization;

namespace Todo.Core;

/// <summary>
/// Отдельная задача списка.
/// </summary>
public class TodoItem
{
    public TodoItem(int id, string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Название задачи не может быть пустым.", nameof(title));
        }

        Id = id;
        Title = title;
        IsDone = false;
        CreatedAt = DateTime.UtcNow;
    }

    [JsonInclude]
    public int Id { get; private set; }

    [JsonInclude]
    public string Title { get; private set; }

    [JsonInclude]
    public bool IsDone { get; private set; }

    [JsonInclude]
    public DateTime CreatedAt { get; private set; }

    public void ChangeTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Название задачи не может быть пустым.", nameof(title));
        }

        Title = title;
    }

    public void MarkAsDone()
    {
        IsDone = true;
    }
}
