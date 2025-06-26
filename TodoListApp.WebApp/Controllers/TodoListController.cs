using Microsoft.AspNetCore.Mvc;
using TodoListApp.Services.Interfaces;
using TodoListApp.WebApi.Models.DTOs;
using TodoListApp.WebApp.Models;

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

    // US02: Show Add form
    [HttpGet]
    public IActionResult Add()
    {
        return this.View();
    }

    // US02: Handle Add form POST
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(TodoListWebApiModel model)
    {
        if (!ModelState.IsValid)
        {
            return this.View(model);
        }

        var dto = new TodoListDto
        {
            Title = model.Title,
            Description = model.Description,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };

        _ = await this.todoListWebApiService.AddAsync(dto);
        return this.RedirectToAction(nameof(IndexAsync));
    }

    // US03: Show Delete confirmation
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var dto = await this.todoListWebApiService.GetByIdAsync(id);
        if (dto == null)
        {
            return NotFound();
        }

        var model = new TodoListWebApiModel
        {
            Id = dto.Id,
            Title = dto.Title,
            Description = dto.Description,
            CreatedAt = dto.CreatedAt,
            UpdatedAt = dto.UpdatedAt,
        };

        return this.View(model);
    }

    // US03: Handle Delete POST
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        _ = await this.todoListWebApiService.DeleteAsync(id);
        return this.RedirectToAction(nameof(this.IndexAsync));
    }

    // US04: Show Edit form
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var dto = await this.todoListWebApiService.GetByIdAsync(id);
        if (dto == null)
        {
            return NotFound();
        }

        var model = new TodoListWebApiModel
        {
            Id = dto.Id,
            Title = dto.Title,
            Description = dto.Description,
            CreatedAt = dto.CreatedAt,
            UpdatedAt = dto.UpdatedAt,
        };

        return this.View(model);
    }

    // US04: Handle Edit form POST
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(TodoListWebApiModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        if (!this.ModelState.IsValid)
        {
            return this.View(model);
        }

        var dto = new TodoListDto
        {
            Id = model.Id,
            Title = model.Title,
            Description = model.Description,
            CreatedAt = model.CreatedAt,
            UpdatedAt = DateTime.UtcNow,
        };

        _ = await this.todoListWebApiService.UpdateAsync(dto);
        return this.RedirectToAction(nameof(IndexAsync));
    }
}
