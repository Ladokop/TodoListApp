using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApp.Models;
using TodoListApp.WebApp.Services;

namespace TodoListApp.WebApp.Controllers;

/// <summary>
/// Controller for displaying to-do lists in the browser UI.
/// </summary>
public class TodoListController : Controller
{
    private readonly ILogger<TodoListController> logger;
    private readonly ITodoListWebApiService todoListWebApiService;

    public TodoListController(ITodoListWebApiService todoListWebApiService, ILogger<TodoListController> logger)
    {
        this.todoListWebApiService = todoListWebApiService;
        this.logger = logger;
    }

    /// <summary>
    /// Shows the list of to-do lists.
    /// </summary>
    public async Task<IActionResult> IndexAsync()
    {
        var todoListDtos = await this.todoListWebApiService.GetAllAsync();
        var viewModels = todoListDtos.Select(dto => new TodoListWebApiModel
        {
            Id = dto.Id,
            Title = dto.Title,
            Description = dto.Description,
            CreatedAt = dto.CreatedAt,
            UpdatedAt = dto.UpdatedAt,
        }).ToList();

        return this.View(viewModels);
    }

}
