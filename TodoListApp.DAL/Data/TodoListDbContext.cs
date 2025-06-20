using Microsoft.EntityFrameworkCore;
using TodoListApp.DAL.Entities;

namespace TodoListApp.DAL.Data
{
    public class TodoListDbContext : DbContext
    {
        public TodoListDbContext(DbContextOptions<TodoListDbContext> options)
            : base(options)
        {
        }

        public DbSet<TodoListEntity> TodoLists { get; set; } = null!;
    }
}
