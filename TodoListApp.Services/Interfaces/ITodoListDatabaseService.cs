using TodoListApp.WebApi.Models.DTOs;

namespace TodoListApp.Services.Interfaces;

/// <summary>
/// Defines database operations for managing to-do lists.
/// </summary>
public interface ITodoListDatabaseService
{
    /// <summary>
    /// Gets all to-do lists asynchronously.
    /// </summary>
    /// <returns>A list of all to-do lists.</returns>
    Task<List<TodoListDto>> GetAllAsync();

    /// <summary>
    /// Gets a to-do list by its identifier asynchronously.
    /// </summary>
    /// <param name="id">The identifier of the to-do list.</param>
    /// <returns>The to-do list if found; otherwise, null.</returns>
    Task<TodoListDto?> GetByIdAsync(int id);

    /// <summary>
    /// Adds a new to-do list asynchronously.
    /// </summary>
    /// <param name="todoList">The to-do list to add.</param>
    /// <returns>The added to-do list with its new identifier.</returns>
    Task<TodoListDto> AddAsync(TodoListDto todoList);

    /// <summary>
    /// Deletes a to-do list by its identifier asynchronously.
    /// </summary>
    /// <param name="id">The identifier of the to-do list to delete.</param>
    /// <returns>True if the to-do list was deleted; otherwise, false.</returns>
    Task<bool> DeleteAsync(int id);

    /// <summary>
    /// Updates an existing to-do list asynchronously.
    /// </summary>
    /// <param name="todoList">The to-do list with updated information.</param>
    /// <returns>The updated to-do list if found; otherwise, null.</returns>
    Task<TodoListDto?> UpdateAsync(TodoListDto todoList);
}
