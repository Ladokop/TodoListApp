using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using TodoListApp.Services.Implementations.Logging;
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
    private readonly ILogger<TodoListWebApiService> logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoListWebApiService"/> class.
    /// </summary>
    /// <param name="httpClient">The HTTP client used to communicate with the Web API.</param>
    /// <param name="logger">The logger instance.</param>
    public TodoListWebApiService(HttpClient httpClient, ILogger<TodoListWebApiService> logger)
    {
        this.httpClient = httpClient;
        this.logger = logger;
    }

    /// <summary>
    /// Gets all to-do lists asynchronously.
    /// </summary>
    /// <returns>A list of all to-do lists.</returns>
    public async Task<List<TodoListDto>> GetAllAsync()
    {
        WebApiServiceLogging.RequestingAll(this.logger);
        try
        {
            var webApiModels = await this.httpClient.GetFromJsonAsync<List<TodoListModel>>("api/TodoList") ?? new List<TodoListModel>();
            var result = webApiModels.Select(model => new TodoListDto
            {
                Id = model.Id,
                Title = model.Title,
                Description = model.Description,
                CreatedAt = model.CreatedAt,
                UpdatedAt = model.UpdatedAt,
            }).ToList();
            WebApiServiceLogging.ReceivedCount(this.logger, result.Count);
            return result;
        }
        catch (HttpRequestException ex)
        {
            WebApiServiceLogging.HttpErrorGettingAll(this.logger, ex);
            throw;
        }
        catch (Exception ex)
        {
            WebApiServiceLogging.GeneralErrorGettingAll(this.logger, ex);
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
        WebApiServiceLogging.RequestingById(this.logger, id);
        try
        {
            var result = await this.httpClient.GetFromJsonAsync<TodoListDto>($"api/TodoList/{id}");
            if (result == null)
            {
                WebApiServiceLogging.NotFound(this.logger, id);
            }
            else
            {
                WebApiServiceLogging.ReceivedById(this.logger, id);
            }

            return result;
        }
        catch (HttpRequestException ex)
        {
            WebApiServiceLogging.HttpErrorGettingById(this.logger, id, ex);
            throw;
        }
        catch (Exception ex)
        {
            WebApiServiceLogging.GeneralErrorGettingById(this.logger, id, ex);
            throw;
        }
    }

    /// <summary>
    /// Adds a new to-do list asynchronously.
    /// </summary>
    /// <param name="todoList">The to-do list to add.</param>
    /// <returns>The added to-do list with its new identifier.</returns>
    public async Task<TodoListDto> AddAsync(TodoListDto todoList)
    {
        ArgumentNullException.ThrowIfNull(todoList, nameof(todoList));
        WebApiServiceLogging.Adding(this.logger, todoList.Title);
        try
        {
            var response = await this.httpClient.PostAsJsonAsync("api/TodoList", todoList);
            _ = response.EnsureSuccessStatusCode();
            var result = (await response.Content.ReadFromJsonAsync<TodoListDto>()) ?? throw new InvalidOperationException("Failed to deserialize the response from the API.");
            WebApiServiceLogging.Added(this.logger, result.Id);
            return result;
        }
        catch (HttpRequestException ex)
        {
            WebApiServiceLogging.HttpErrorAdding(this.logger, ex);
            throw;
        }
        catch (Exception ex)
        {
            WebApiServiceLogging.GeneralErrorAdding(this.logger, ex);
            throw;
        }
    }

    /// <summary>
    /// Deletes a to-do list by its identifier asynchronously.
    /// </summary>
    /// <param name="id">The identifier of the to-do list to delete.</param>
    /// <returns>True if the to-do list was deleted; otherwise, false.</returns>
    public async Task<bool> DeleteAsync(int id)
    {
        WebApiServiceLogging.Deleting(this.logger, id);
        try
        {
            var uri = new Uri($"api/TodoList/{id}", UriKind.Relative);
            var response = await this.httpClient.DeleteAsync(uri);
            if (response.IsSuccessStatusCode)
            {
                WebApiServiceLogging.Deleted(this.logger, id);
            }
            else
            {
                WebApiServiceLogging.DeleteFailed(this.logger, id, response.StatusCode.ToString());
            }

            return response.IsSuccessStatusCode;
        }
        catch (HttpRequestException ex)
        {
            WebApiServiceLogging.HttpErrorDeleting(this.logger, id, ex);
            throw;
        }
        catch (Exception ex)
        {
            WebApiServiceLogging.GeneralErrorDeleting(this.logger, id, ex);
            throw;
        }
    }

    /// <summary>
    /// Updates an existing to-do list asynchronously.
    /// </summary>
    /// <param name="todoList">The to-do list with updated information.</param>
    /// <returns>The updated to-do list if found; otherwise, null.</returns>
    public async Task<TodoListDto?> UpdateAsync(TodoListDto todoList)
    {
        ArgumentNullException.ThrowIfNull(todoList);
        WebApiServiceLogging.Updating(this.logger, todoList.Id);
        try
        {
            var response = await this.httpClient.PutAsJsonAsync($"api/TodoList/{todoList.Id}", todoList);
            if (!response.IsSuccessStatusCode)
            {
                WebApiServiceLogging.UpdateFailed(this.logger, todoList.Id, response.StatusCode.ToString());
                return null;
            }

            var result = await response.Content.ReadFromJsonAsync<TodoListDto>();
            WebApiServiceLogging.Updated(this.logger, todoList.Id);
            return result;
        }
        catch (HttpRequestException ex)
        {
            WebApiServiceLogging.HttpErrorUpdating(this.logger, todoList.Id, ex);
            throw;
        }
        catch (Exception ex)
        {
            WebApiServiceLogging.GeneralErrorUpdating(this.logger, todoList.Id, ex);
            throw;
        }
    }
}
