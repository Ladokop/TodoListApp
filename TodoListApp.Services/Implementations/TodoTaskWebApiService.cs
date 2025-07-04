using System.Net.Http.Json;
using TodoListApp.Services.Interfaces;
using TodoListApp.WebApi.Models.DTOs;

namespace TodoListApp.Services.Implementations;

public class TodoTaskWebApiService : ITodoTaskWebApiService
{
    private readonly HttpClient httpClient;

    public TodoTaskWebApiService(HttpClient httpClient)
    {
        this.httpClient = httpClient;
    }

    public async Task<List<TodoTaskDto>> GetAllByTodoListIdAsync(int todoListId)
    {
        return await this.httpClient.GetFromJsonAsync<List<TodoTaskDto>>($"api/todotask/list/{todoListId}") ?? [];
    }

    public async Task<TodoTaskDto?> GetByIdAsync(int id)
    {
        return await this.httpClient.GetFromJsonAsync<TodoTaskDto>($"api/todotask/{id}");
    }

    public async Task<TodoTaskDto?> AddAsync(TodoTaskDto todoTask)
    {
        var response = await this.httpClient.PostAsJsonAsync("api/todotask", todoTask);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await response.Content.ReadFromJsonAsync<TodoTaskDto>();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var uri = new Uri($"api/todotask/{id}", UriKind.Relative);
        var response = await this.httpClient.DeleteAsync(uri);
        return response.IsSuccessStatusCode;
    }

    public async Task<TodoTaskDto?> UpdateAsync(TodoTaskDto todoTask)
    {
        ArgumentNullException.ThrowIfNull(todoTask);

        var response = await this.httpClient.PutAsJsonAsync($"api/todotask/{todoTask.Id}", todoTask);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await response.Content.ReadFromJsonAsync<TodoTaskDto>();
    }
}
