using Microsoft.EntityFrameworkCore;
using TodoListApp.DataAccess.Entities;

namespace TodoListApp.DataAccess.Data
{
    /// <summary>
    /// Represents the Entity Framework Core database context for the TodoList application.
    /// Provides access to the TodoLists table and manages entity persistence.
    /// </summary>
    public class TodoListDbContext : DbContext
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TodoListDbContext"/> class
        /// using the specified options.
        /// </summary>
        /// <param name="options">The options to be used by the DbContext.</param>
        public TodoListDbContext(DbContextOptions<TodoListDbContext> options)
            : base(options)
        {
        }

        /// <summary>
        /// Gets or sets the TodoLists table in the database.
        /// </summary>
        public DbSet<TodoListEntity> TodoLists { get; set; } = null!;

        /// <summary>
        /// Gets or sets the TodoTasks table in the database.
        /// </summary>
        public DbSet<TodoTaskEntity> TodoTasks { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            _ = modelBuilder.Entity<TodoListEntity>()
                .HasMany(l => l.TodoTasks)
                .WithOne(t => t.TodoList)
                .HasForeignKey(t => t.TodoListId)
                .OnDelete(DeleteBehavior.Cascade); // Optional: cascade delete tasks when a list is deleted
        }

    }
}
