using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TodoListApp.DataAccess.Data;
using TodoListApp.DataAccess.Entities;
using TodoListApp.Services.Interfaces;
using TodoListApp.WebApi.Models.DTOs;

namespace TodoListApp.Services.Implementations;
public class TodoTaskDatabaseService : ITodoTaskDatabaseService
{
    private readonly TodoListDbContext context;
    private readonly ILogger<TodoTaskDatabaseService> logger;

    public TodoTaskDatabaseService(TodoListDbContext context, ILogger<TodoTaskDatabaseService> logger)
    {
        this.context = context;
        this.logger = logger;
    }

    public async Task<List<TodoTaskDto>> GetAllByTodoListIdAsync(int todoListId)
    {
        var tasks = await this.context.TodoTasks
            .Where(t => t.TodoListId == todoListId)
            .ToListAsync();

        return tasks.Select(entity => new TodoTaskDto
        {
            Id = entity.Id,
            Title = entity.Title,
            Description = entity.Description,
            DueDate = entity.DueDate ?? default,
            IsCompleted = entity.IsCompleted,
            TodoListId = entity.TodoListId,
        }).ToList();
    }

    public async Task<TodoTaskDto?> GetByIdAsync(int id)
    {
        var entity = await this.context.TodoTasks.FindAsync(id);
        if (entity == null)
        {
            return null;
        }

        return new TodoTaskDto
        {
            Id = entity.Id,
            Title = entity.Title,
            Description = entity.Description,
            DueDate = entity.DueDate ?? default,
            IsCompleted = entity.IsCompleted,
            TodoListId = entity.TodoListId,
        };
    }

    public async Task<TodoTaskDto> AddAsync(TodoTaskDto todoTask)
    {
        if (todoTask == null)
        {
            throw new ArgumentNullException(nameof(todoTask), "The todoTask parameter cannot be null.");
        }

        // Validate that the TodoList exists
        var todoListExists = await this.context.TodoLists.AnyAsync(l => l.Id == todoTask.TodoListId);
        if (!todoListExists)
        {
            throw new InvalidOperationException(message: $"TodoList with Id {todoTask.TodoListId} does not exist.");
        }

        var entity = new TodoTaskEntity
        {
            Title = todoTask.Title,
            Description = todoTask.Description,
            DueDate = todoTask.DueDate,
            IsCompleted = todoTask.IsCompleted,
            TodoListId = todoTask.TodoListId,
        };

        _ = this.context.TodoTasks.Add(entity);
        _ = await this.context.SaveChangesAsync();

        return new TodoTaskDto
        {
            Id = entity.Id,
            Title = entity.Title,
            Description = entity.Description,
            DueDate = entity.DueDate ?? default,
            IsCompleted = entity.IsCompleted,
            TodoListId = entity.TodoListId,
        };
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await this.context.TodoTasks.FindAsync(id);
        if (entity == null)
        {
            return false;
        }

        _ = this.context.TodoTasks.Remove(entity);
        _ = await this.context.SaveChangesAsync();
        return true;
    }

    public async Task<TodoTaskDto?> UpdateAsync(TodoTaskDto todoTask)
    {
        if (todoTask == null)
        {
            throw new ArgumentNullException(nameof(todoTask), "The todoTask parameter cannot be null.");
        }

        var entity = await this.context.TodoTasks.FindAsync(todoTask.Id);
        if (entity == null)
        {
            return null;
        }

        entity.Title = todoTask.Title;
        entity.Description = todoTask.Description;
        entity.DueDate = todoTask.DueDate;
        entity.IsCompleted = todoTask.IsCompleted;
        entity.TodoListId = todoTask.TodoListId;

        _ = await this.context.SaveChangesAsync();

        return new TodoTaskDto
        {
            Id = entity.Id,
            Title = entity.Title,
            Description = entity.Description,
            DueDate = entity.DueDate ?? default,
            IsCompleted = entity.IsCompleted,
            TodoListId = entity.TodoListId,
        };
    }
}
