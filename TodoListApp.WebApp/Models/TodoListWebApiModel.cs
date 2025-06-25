namespace TodoListApp.WebApp.Models;

/// <summary>
/// Represents a to-do list item for the WebApp UI.
/// </summary>
public class TodoListWebApiModel
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}
