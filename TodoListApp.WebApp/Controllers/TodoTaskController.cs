using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.Services.Implementations;
using TodoListApp.Services.Interfaces;
using TodoListApp.WebApi.Models.DTOs;
using TodoListApp.WebApi.Models.Models;

namespace TodoListApp.WebApp.Controllers;

[Authorize]
public class TodoTaskController : Controller
{
    private readonly TodoTaskWebApiService todoTaskWebApiService;

    public TodoTaskController(ITodoTaskWebApiService todoTaskWebApiService)
    {
        // Use null-coalescing operator to ensure non-null assignment
        this.todoTaskWebApiService = (TodoTaskWebApiService?)todoTaskWebApiService
            ?? throw new ArgumentNullException(nameof(todoTaskWebApiService));
    }

    // Updated Index method to include ModelState.IsValid check
    public async Task<IActionResult> Index(int todoListId)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState);
        }

        var dtos = await this.todoTaskWebApiService.GetAllByTodoListIdAsync(todoListId);
        var models = dtos.Select(dto => new TodoTaskModel(
            dto.Id,
            dto.Title,
            dto.Description ?? string.Empty,
            dto.DueDate,
            dto.IsCompleted
        )).ToList();
        this.ViewBag.TodoListId = todoListId;
        return this.View(models);
    }

    // Show add form
    [HttpGet]
    public IActionResult Add(int todoListId)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState);
        }

        this.ViewBag.TodoListId = todoListId;
        return this.View();
    }

    // Handle add form
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(TodoTaskModel model, int todoListId)
    {
        ArgumentNullException.ThrowIfNull(model);

        if (!this.ModelState.IsValid)
        {
            this.ViewBag.TodoListId = todoListId;
            return this.View(model);
        }

        var dto = new TodoTaskDto
        {
            Title = model.Title,
            Description = model.Description,
            DueDate = model.DueDate ?? DateTime.UtcNow,
            IsCompleted = model.IsCompleted,
            TodoListId = todoListId,
        };

        _ = await this.todoTaskWebApiService.AddAsync(dto);
        return this.RedirectToAction("Index", new { todoListId });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState);
        }

        var dto = await this.todoTaskWebApiService.GetByIdAsync(id);
        if (dto == null)
        {
            return this.NotFound();
        }

        var model = new TodoTaskModel(
            dto.Id,
            dto.Title,
            dto.Description ?? string.Empty,
            dto.DueDate,
            dto.IsCompleted
        );

        this.ViewBag.TodoListId = dto.TodoListId;
        return this.View(model);
    }

    // Handle edit form
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(TodoTaskModel model, int todoListId)
    {

        if (model == null)
        {
            return this.BadRequest("Model cannot be null.");
        }

        if (!this.ModelState.IsValid)
        {
            this.ViewBag.TodoListId = todoListId;
            return this.View(model);
        }

        var dto = new TodoTaskDto
        {
            Id = model.Id,
            Title = model.Title,
            Description = model.Description,
            DueDate = model.DueDate ?? DateTime.UtcNow,
            IsCompleted = model.IsCompleted,
            TodoListId = todoListId,
        };

        _ = await this.todoTaskWebApiService.UpdateAsync(dto);
        return this.RedirectToAction("Index", new { todoListId });
    }

    // Updated Delete method to include ModelState.IsValid check
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState);
        }

        var dto = await this.todoTaskWebApiService.GetByIdAsync(id);
        if (dto == null)
        {
            return this.NotFound();
        }

        var model = new TodoTaskModel(
            dto.Id,
            dto.Title,
            dto.Description ?? string.Empty,
            dto.DueDate,
            dto.IsCompleted
        );

        this.ViewBag.TodoListId = dto.TodoListId;
        this.ViewBag.IsDeleteAction = true; // Add a flag to distinguish Delete view.
        return this.View("Delete", model); // Explicitly specify the "Delete" view.
    }

    // Handle delete
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, int todoListId)
    {
        if (!this.ModelState.IsValid)
        {
            return this.BadRequest(this.ModelState);
        }

        _ = await this.todoTaskWebApiService.DeleteAsync(id);
        return this.RedirectToAction("Index", new { todoListId });
    }
}
