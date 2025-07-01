namespace TodoListApp.WebApi.Models.DTOs;

/// <summary>
/// Represents a to-do list with an identifier, title, and creation date.
/// </summary>
public class TodoListDto
{
    /// <summary>
    /// Gets or sets initializes a new instance of the <see cref="TodoListDto"/> class with the specified identifier.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the title of the to-do list.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the description of the to-do list.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the date and time when the to-do list was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Gets or sets the date and time when the to-do list was last updated.
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Gets or sets the list of tasks associated with this to-do list.
    /// </summary>
    public List<TodoTaskDto> Tasks { get; set; } = new List<TodoTaskDto>();
}
