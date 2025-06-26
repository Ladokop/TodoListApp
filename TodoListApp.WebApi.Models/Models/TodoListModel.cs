namespace TodoListApp.WebApi.Models.Models;

/// <summary>
/// Represents a to-do list model used for API responses and requests.
/// </summary>
public class TodoListModel : AbstractModel
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TodoListModel"/> class.
    /// </summary>
    public TodoListModel()
        : base()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoListModel"/> class with the specified identifier.
    /// </summary>
    /// <param name="id">The unique identifier for the to-do list.</param>
    public TodoListModel(int id)
        : base(id)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoListModel"/> class with all properties.
    /// </summary>
    /// <param name="id">The unique identifier for the to-do list.</param>
    /// <param name="title">The title of the to-do list.</param>
    /// <param name="description">The description of the to-do list.</param>
    /// <param name="createdAt">The creation date and time.</param>
    /// <param name="updatedAt">The last updated date and time.</param>
    public TodoListModel(int id, string title, string description, DateTime createdAt, DateTime updatedAt)
        : base(id)
    {
        this.Title = title;
        this.Description = description;
        this.CreatedAt = createdAt;
        this.UpdatedAt = updatedAt;
    }

    /// <summary>
    /// Gets or sets the title of the to-do list.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the description of the to-do list.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the creation date and time of the to-do list.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Gets or sets the last updated date and time of the to-do list.
    /// </summary>
    public DateTime UpdatedAt { get; set; }
}
