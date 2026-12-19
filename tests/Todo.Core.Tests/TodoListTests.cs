using System.Text.Json;
using Todo.Core;
using Xunit;

namespace Todo.Core.Tests;

public class TodoListTests
{
    [Fact]
    public void Add_AssignsIncreasingIds_AndStoresTitle()
    {
        var list = new TodoList();

        var first = list.Add("Купить хлеб");
        var second = list.Add("Сделать лабораторную");

        Assert.Equal(1, first.Id);
        Assert.Equal(2, second.Id);
        Assert.Equal("Купить хлеб", first.Title);
        Assert.False(first.IsDone);
        Assert.Equal(2, list.Count);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Add_WithEmptyTitle_ThrowsArgumentException(string title)
    {
        var list = new TodoList();

        Assert.Throws<ArgumentException>(() => list.Add(title));
    }

    [Fact]
    public void Remove_ExistingId_RemovesItem()
    {
        var list = new TodoList();
        var item = list.Add("Задача");

        var removed = list.Remove(item.Id);

        Assert.True(removed);
        Assert.Empty(list.Items);
    }

    [Fact]
    public void Remove_UnknownId_ReturnsFalse()
    {
        var list = new TodoList();
        list.Add("Задача");

        var removed = list.Remove(999);

        Assert.False(removed);
        Assert.Single(list.Items);
    }

    [Fact]
    public void MarkAsDone_ExistingId_MarksItemDone()
    {
        var list = new TodoList();
        var item = list.Add("Задача");

        var marked = list.MarkAsDone(item.Id);

        Assert.True(marked);
        Assert.True(item.IsDone);
    }

    [Fact]
    public void MarkAsDone_UnknownId_ReturnsFalse()
    {
        var list = new TodoList();

        var marked = list.MarkAsDone(42);

        Assert.False(marked);
    }

    [Fact]
    public void FindById_ReturnsItemOrNull()
    {
        var list = new TodoList();
        var item = list.Add("Задача");

        Assert.Same(item, list.FindById(item.Id));
        Assert.Null(list.FindById(12345));
    }

    [Fact]
    public void SaveAndLoad_RestoresItemsAndCounter()
    {
        var path = Path.Combine(Path.GetTempPath(), $"todo-{Guid.NewGuid():N}.json");
        try
        {
            var list = new TodoList();
            var first = list.Add("Первая");
            list.Add("Вторая");
            list.MarkAsDone(first.Id);

            list.Save(path);
            var loaded = TodoList.Load(path);

            Assert.Equal(2, loaded.Count);
            Assert.Equal("Первая", loaded.Items[0].Title);
            Assert.True(loaded.Items[0].IsDone);
            Assert.Equal("Вторая", loaded.Items[1].Title);

            var next = loaded.Add("Третья");
            Assert.Equal(3, next.Id);
        }
        finally
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }

    [Fact]
    public void Save_WritesValidJsonArray()
    {
        var path = Path.Combine(Path.GetTempPath(), $"todo-{Guid.NewGuid():N}.json");
        try
        {
            var list = new TodoList();
            list.Add("Задача");

            list.Save(path);

            using var document = JsonDocument.Parse(File.ReadAllText(path));
            Assert.Equal(JsonValueKind.Array, document.RootElement.ValueKind);
            Assert.Equal(1, document.RootElement.GetArrayLength());
        }
        finally
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }
}
