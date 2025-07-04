using System.ComponentModel.DataAnnotations.Schema;

namespace TodoListApp.DataAccess.Entities
{
    [Table("TodoLists")]
    /// <summary>
    /// Represents a to-do list entity with a title, description, and timestamps.
    /// Inherits from <see cref="BaseEntity"/>.
    /// </summary>
    public class TodoListEntity : BaseEntity
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TodoListEntity"/> class with a specified Id.
        /// </summary>
        /// <param name="id">The unique identifier for the to-do list.</param>
        public TodoListEntity(int id)
            : base(id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TodoListEntity"/> class with specified properties.
        /// </summary>
        /// <param name="id">The unique identifier for the to-do list.</param>
        /// <param name="title">The title of the to-do list.</param>
        /// <param name="description">The description of the to-do list.</param>
        /// <param name="createdAt">The creation date and time of the to-do list (in UTC).</param>
        /// <param name="updatedAt">The last updated date and time of the to-do list (in UTC).</param>
        public TodoListEntity(int id, string title, string description, DateTime createdAt, DateTime updatedAt)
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
        [Column("title")]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the description of the to-do list.
        /// </summary>
        [Column("description")]
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the creation date and time of the to-do list (in UTC).
        /// </summary>
        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Gets or sets the last updated date and time of the to-do list (in UTC).
        /// </summary>
        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Navigation property for the tasks in this to-do list.
        /// </summary>
        public virtual ICollection<TodoTaskEntity> TodoTasks { get; set; } = [];
    }
}
