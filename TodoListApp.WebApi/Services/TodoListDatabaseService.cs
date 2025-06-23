using Microsoft.EntityFrameworkCore;
using TodoListApp.WebApi.Data;
using TodoListApp.WebApi.DTO;
using TodoListApp.WebApi.Entities;

namespace TodoListApp.WebApi.Services;

/// <summary>
/// Provides database operations for to-do lists.
/// </summary>
public class TodoListDatabaseService : ITodoListDatabaseService
{
    private readonly TodoListDbContext context;

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoListDatabaseService"/> class.
    /// </summary>
    /// <param name="context">The database context.</param>
    public TodoListDatabaseService(TodoListDbContext context)
    {
        this.context = context;
    }

    /// <inheritdoc/>
    public async Task<List<TodoList>> GetAllAsync()
    {
        return await this.context.TodoLists
            .Select(e => new TodoList { Title = e.Title, CreatedAt = e.CreatedAt })
            .ToListAsync();
    }

    /// <inheritdoc/>
    public async Task<TodoList?> GetByIdAsync(int id)
    {
        var entity = await this.context.TodoLists.FindAsync(id);
        return entity == null ? null : new TodoList { Title = entity.Title, CreatedAt = entity.CreatedAt };
    }

    /// <inheritdoc/>
    public async Task<TodoList> AddAsync(TodoList todoList)
    {
        ArgumentNullException.ThrowIfNull(todoList);

        var entity = new TodoListEntity(todoList.Id) { Title = todoList.Title, CreatedAt = DateTime.UtcNow };
        _ = this.context.TodoLists.Add(entity);
        _ = await this.context.SaveChangesAsync();
        todoList.Id = entity.Id;
        todoList.CreatedAt = entity.CreatedAt;
        return todoList;
    }

    /// <inheritdoc/>
    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await this.context.TodoLists.FindAsync(id);
        if (entity == null)
        {
            return false;
        }
        else
        {
            _ = this.context.TodoLists.Remove(entity);
            _ = await this.context.SaveChangesAsync();
            return true;
        }
    }

    /// <inheritdoc/>
    public async Task<TodoList?> UpdateAsync(TodoList todoList)
    {
        ArgumentNullException.ThrowIfNull(todoList);

        var entity = await this.context.TodoLists.FindAsync(todoList.Id);
        if (entity == null)
        {
            return null;
        }

        entity.Title = todoList.Title;
        _ = await this.context.SaveChangesAsync();
        return new TodoList { Title = entity.Title, CreatedAt = entity.CreatedAt };
    }
}
