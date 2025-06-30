using System.ComponentModel.DataAnnotations.Schema;

namespace TodoListApp.DataAccess.Entities;
[Table("TodoTasks")]
public class TodoTaskEntity : BaseEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TodoTaskEntity"/> class.
    /// </summary>
    public TodoTaskEntity() : base() { }

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoTaskEntity"/> class with a specified Id.
    /// </summary>
    /// <param name="id">The unique identifier for the task.</param>
    public TodoTaskEntity(int id) : base(id) { }

    /// <summary>
    /// Gets or sets the title of the task.
    /// </summary>
    [Column("title")]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the description of the task.
    /// </summary>
    [Column("description")]
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the due date of the task.
    /// </summary>
    [Column("due_date")]
    public DateTime? DueDate { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the task is completed.
    /// </summary>
    [Column("is_completed")]
    public bool IsCompleted { get; set; }

    /// <summary>
    /// Gets or sets the foreign key to the parent to-do list.
    /// </summary>
    [ForeignKey(nameof(TodoList))]
    public int TodoListId { get; set; }

    /// <summary>
    /// Navigation property to the parent to-do list.
    /// </summary>
    public virtual TodoListEntity? TodoList { get; set; }
}
