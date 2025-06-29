using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TodoListApp.DataAccess.Data;
using TodoListApp.DataAccess.Entities;
using TodoListApp.Services.Implementations.Logging;
using TodoListApp.Services.Interfaces;
using TodoListApp.WebApi.Models.DTOs;

namespace TodoListApp.Services.Implementations;

/// <summary>
/// Provides database operations for to-do lists.
/// </summary>
public class TodoListDatabaseService : ITodoListDatabaseService
{
    private readonly TodoListDbContext context;
    private readonly ILogger<TodoListDatabaseService> logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoListDatabaseService"/> class.
    /// </summary>
    /// <param name="context">The database context.</param>
    /// <param name="logger">The logger instance.</param>
    public TodoListDatabaseService(TodoListDbContext context, ILogger<TodoListDatabaseService> logger)
    {
        this.context = context;
        this.logger = logger;
    }

    /// <inheritdoc/>
    public async Task<List<TodoListDto>> GetAllAsync()
    {
        DatabaseServiceLogging.GettingAll(this.logger);
        var result = await this.context.TodoLists
            .Select(e => new TodoListDto
            {
                Id = e.Id,
                Title = e.Title,
                Description = e.Description,
                CreatedAt = e.CreatedAt,
                UpdatedAt = e.UpdatedAt ?? e.CreatedAt,
            })
            .ToListAsync();
        DatabaseServiceLogging.RetrievedCount(this.logger, result.Count);
        return result;
    }

    /// <inheritdoc/>
    public async Task<TodoListDto?> GetByIdAsync(int id)
    {
        DatabaseServiceLogging.GettingById(this.logger, id);
        var entity = await this.context.TodoLists.FindAsync(id);
        if (entity == null)
        {
            DatabaseServiceLogging.NotFound(this.logger, id);
            return null;
        }

        DatabaseServiceLogging.RetrievedById(this.logger, id);
        return new TodoListDto { Title = entity.Title, CreatedAt = entity.CreatedAt };
    }

    /// <inheritdoc/>
    public async Task<TodoListDto> AddAsync(TodoListDto todoList)
    {
        ArgumentNullException.ThrowIfNull(todoList);
        DatabaseServiceLogging.Adding(this.logger, todoList.Title);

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
        DatabaseServiceLogging.Added(this.logger, todoList.Id);
        return todoList;
    }

    /// <inheritdoc/>
    public async Task<bool> DeleteAsync(int id)
    {
        DatabaseServiceLogging.Deleting(this.logger, id);
        var entity = await this.context.TodoLists.FindAsync(id);
        if (entity == null)
        {
            DatabaseServiceLogging.NotFoundForDeletion(this.logger, id);
            return false;
        }
        else
        {
            _ = this.context.TodoLists.Remove(entity);
            _ = await this.context.SaveChangesAsync();
            DatabaseServiceLogging.Deleted(this.logger, id);
            return true;
        }
    }

    /// <inheritdoc/>
    public async Task<TodoListDto?> UpdateAsync(TodoListDto todoList)
    {
        ArgumentNullException.ThrowIfNull(todoList);
        DatabaseServiceLogging.Updating(this.logger, todoList.Id);

        var entity = await this.context.TodoLists.FindAsync(todoList.Id);
        if (entity == null)
        {
            DatabaseServiceLogging.NotFoundForUpdate(this.logger, todoList.Id);
            return null;
        }

        entity.Title = todoList.Title;
        entity.Description = todoList.Description;
        entity.UpdatedAt = DateTime.UtcNow;
        _ = await this.context.SaveChangesAsync();

        DatabaseServiceLogging.Updated(this.logger, entity.Id);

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
