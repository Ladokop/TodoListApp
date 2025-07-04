using TodoListApp.WebApi.Models.DTOs;

namespace TodoListApp.Services.Interfaces;

/// <summary>
/// Defines Web API operations for managing to-do tasks from the WebApp.
/// </summary>
public interface ITodoTaskWebApiService
{
    /// <summary>
    /// Gets all tasks for a specific to-do list asynchronously.
    /// </summary>
    /// <param name="todoListId">The identifier of the to-do list.</param>
    /// <returns>A list of tasks in the specified to-do list.</returns>
    Task<List<TodoTaskDto>> GetAllByTodoListIdAsync(int todoListId);

    /// <summary>
    /// Gets a task by its identifier asynchronously.
    /// </summary>
    /// <param name="id">The identifier of the task.</param>
    /// <returns>The task if found; otherwise, null.</returns>
    Task<TodoTaskDto?> GetByIdAsync(int id);

    /// <summary>
    /// Adds a new task asynchronously.
    /// </summary>
    /// <param name="todoTask">The task to add.</param>
    /// <returns>The added task with its new identifier.</returns>
    Task<TodoTaskDto?> AddAsync(TodoTaskDto todoTask);

    /// <summary>
    /// Deletes a task by its identifier asynchronously.
    /// </summary>
    /// <param name="id">The identifier of the task to delete.</param>
    /// <returns>True if the task was deleted; otherwise, false.</returns>
    Task<bool> DeleteAsync(int id);

    /// <summary>
    /// Updates an existing task asynchronously.
    /// </summary>
    /// <param name="todoTask">The task with updated information.</param>
    /// <returns>The updated task if found; otherwise, null.</returns>
    Task<TodoTaskDto?> UpdateAsync(TodoTaskDto todoTask);
}
