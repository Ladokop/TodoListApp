using System.ComponentModel.DataAnnotations;

namespace TodoListApp.WebApi.Entities
{
    /// <summary>
    /// Represents a to-do list entity with a title, description, and timestamps.
    /// Inherits from <see cref="BaseEntity"/>.
    /// </summary>
    public class TodoListEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the title of the to-do list.
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the description of the to-do list.
        /// </summary>
        [MaxLength(500)]
        public string? Description { get; set; }

        /// <summary>
        /// Gets or sets the creation date and time of the to-do list (in UTC).
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Gets or sets the last updated date and time of the to-do list (in UTC).
        /// </summary>
        public DateTime? UpdatedAt { get; set; }
    }
}
