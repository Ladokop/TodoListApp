using System.Net.Http.Json;
using System.Diagnostics;
using TodoListApp.Services.Interfaces;
using TodoListApp.WebApi.Models.DTOs;
using TodoListApp.WebApi.Models.Models;

namespace TodoListApp.Services.Implementations;

/// <summary>
/// Service for managing to-do lists via the Web API.
/// </summary>
public class TodoListWebApiService : ITodoListWebApiService
{
    private readonly HttpClient httpClient;

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoListWebApiService"/> class.
    /// </summary>
    /// <param name="httpClient">The HTTP client used to communicate with the Web API.</param>
    public TodoListWebApiService(HttpClient httpClient)
    {
        this.httpClient = httpClient;
    }

    /// <summary>
    /// Gets all to-do lists asynchronously.
    /// </summary>
    /// <returns>A list of all to-do lists.</returns>
    public async Task<List<TodoListDto>> GetAllAsync()
    {
        try
        {
            var webApiModels = await this.httpClient.GetFromJsonAsync<List<TodoListModel>>("api/TodoList") ?? new List<TodoListModel>();
            return webApiModels.Select(model => new TodoListDto
            {
                Id = model.Id,
                Title = model.Title,
                Description = model.Description,
                CreatedAt = model.CreatedAt,
                UpdatedAt = model.UpdatedAt,
            }).ToList();
        }
        catch (HttpRequestException ex)
        {
            Debug.WriteLine($"HTTP error: {ex.Message}");

            // Optionally log or rethrow
            throw;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"General error: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Gets a to-do list by its identifier asynchronously.
    /// </summary>
    /// <param name="id">The identifier of the to-do list.</param>
    /// <returns>The to-do list if found; otherwise, null.</returns>
    public async Task<TodoListDto?> GetByIdAsync(int id)
    {
        return await this.httpClient.GetFromJsonAsync<TodoListDto>($"api/TodoList/{id}");
    }

    /// <summary>
    /// Adds a new to-do list asynchronously.
    /// </summary>
    /// <param name="todoList">The to-do list to add.</param>
    /// <returns>The added to-do list with its new identifier.</returns>
    public async Task<TodoListDto> AddAsync(TodoListDto todoList)
    {
        var response = await this.httpClient.PostAsJsonAsync("api/TodoList", todoList);
        _ = response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<TodoListDto>())!;
    }

    /// <summary>
    /// Deletes a to-do list by its identifier asynchronously.
    /// </summary>
    /// <param name="id">The identifier of the to-do list to delete.</param>
    /// <returns>True if the to-do list was deleted; otherwise, false.</returns>
    public async Task<bool> DeleteAsync(int id)
    {
        var uri = new Uri($"api/TodoList/{id}", UriKind.Relative);
        var response = await this.httpClient.DeleteAsync(uri);
        return response.IsSuccessStatusCode;
    }

    /// <summary>
    /// Updates an existing to-do list asynchronously.
    /// </summary>
    /// <param name="todoList">The to-do list with updated information.</param>
    /// <returns>The updated to-do list if found; otherwise, null.</returns>
    public async Task<TodoListDto?> UpdateAsync(TodoListDto todoList)
    {
        ArgumentNullException.ThrowIfNull(todoList);

        var response = await this.httpClient.PutAsJsonAsync($"api/TodoList/{todoList.Id}", todoList);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await response.Content.ReadFromJsonAsync<TodoListDto>();
    }
}
