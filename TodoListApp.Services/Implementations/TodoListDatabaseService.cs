using Microsoft.EntityFrameworkCore;
using TodoListApp.Services.Interfaces;
using TodoListApp.DataAccess.Data;
using TodoListApp.DataAccess.Entities;
using TodoListApp.WebApi.Models.DTOs;

namespace TodoListApp.Services.Implementations;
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
    public async Task<List<TodoListDto>> GetAllAsync()
    {
        return await this.context.TodoLists
            .Select(e => new TodoListDto
            {
                Id = e.Id,
                Title = e.Title,
                Description = e.Description,
                CreatedAt = e.CreatedAt,
                UpdatedAt = e.UpdatedAt ?? e.CreatedAt
            })
            .ToListAsync();
    }

    /// <inheritdoc/>
    public async Task<TodoListDto?> GetByIdAsync(int id)
    {
        var entity = await this.context.TodoLists.FindAsync(id);
        return entity == null ? null : new TodoListDto { Title = entity.Title, CreatedAt = entity.CreatedAt };
    }

    /// <inheritdoc/>
    public async Task<TodoListDto> AddAsync(TodoListDto todoList)
    {
        ArgumentNullException.ThrowIfNull(todoList);

        var now = DateTime.UtcNow;
        var entity = new TodoListEntity(todoList.Id)
        {
            Title = todoList.Title,
            Description = todoList.Description,
            CreatedAt = now,
            UpdatedAt = now,
        };
        _ = this.context.TodoLists.Add(entity);
        _ = await this.context.SaveChangesAsync();
        todoList.Id = entity.Id;
        todoList.CreatedAt = entity.CreatedAt;
        todoList.UpdatedAt = (DateTime)entity.UpdatedAt;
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
    public async Task<TodoListDto?> UpdateAsync(TodoListDto todoList)
    {
        ArgumentNullException.ThrowIfNull(todoList);

        var entity = await this.context.TodoLists.FindAsync(todoList.Id);
        if (entity == null)
        {
            return null;
        }

        entity.Title = todoList.Title;
        entity.Description = todoList.Description;
        entity.UpdatedAt = DateTime.UtcNow;
        _ = await this.context.SaveChangesAsync();

        return new TodoListDto
        {
            Id = entity.Id,
            Title = entity.Title,
            Description = entity.Description,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt ?? entity.CreatedAt,
        };
    }
}
