namespace TodoListApp.WebApi.Models.Models;
public class TodoTaskModel : AbstractModel
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TodoTaskModel"/> class with a default identifier of 0.
    /// </summary>
    public TodoTaskModel()
        : base()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoTaskModel"/> class with the specified identifier.
    /// </summary>
    /// <param name="id">The unique identifier for the to-do task.</param>
    public TodoTaskModel(int id)
        : base(id)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoTaskModel"/> class with all properties.
    /// </summary>
    /// <param name="id">The unique identifier for the to-do task.</param>
    /// <param name="title">The title of the to-do task.</param>
    /// <param name="description">A detailed description of the to-do task.</param>
    /// <param name="dueDate">The due date for the to-do task.</param>
    /// <param name="isCompleted">Indicates whether the to-do task is completed.</param>
    public TodoTaskModel(int id, string title, string description, DateTime dueDate, bool isCompleted)
        : base(id)
    {
        this.Title = title;
        this.Description = description;
        this.DueDate = dueDate;
        this.IsCompleted = isCompleted;
    }

    /// <summary>
    /// Gets or sets the title of the to-do task.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the description of the to-do task.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the due date of the to-do task.
    /// </summary>
    public DateTime? DueDate { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the to-do task is completed.
    /// </summary>
    public bool IsCompleted { get; set; }
}
