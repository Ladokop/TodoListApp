namespace TodoListApp.WebApi.Models.DTOs
{
    public class TodoTaskDto
    {
        /// <summary>
        /// Gets or sets initializes a new instance of the <see cref="TodoTaskDto"/> class with the specified identifier.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets title of to-do task.
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets description of to-do task.
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Gets or sets duedate time of to-do task.
        /// </summary>
        public DateTime DueDate { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets if to-do task is completed or not.
        /// </summary>
        public bool IsCompleted { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the to-do list to which this task belongs.
        /// </summary>
        public int TodoListId { get; set; }
    }
}
