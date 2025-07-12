using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoListApp.Services.Interfaces;
using TodoListApp.WebApi.Models.DTOs;
using TodoListApp.WebApp.Controllers.Logging;
using TodoListApp.WebApp.Models;

namespace TodoListApp.WebApp.Controllers;

/// <summary>
/// Controller for displaying to-do lists in the browser UI.
/// Handles CRUD operations for to-do lists via the Web API service.
/// </summary>
[Authorize]
public class TodoListController : Controller
{
    private readonly ILogger<TodoListController> logger;
    private readonly ITodoListWebApiService todoListWebApiService;

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoListController"/> class.
    /// </summary>
    /// <param name="todoListWebApiService">Service for interacting with the to-do list Web API.</param>
    /// <param name="logger">Logger instance for this controller.</param>
    public TodoListController(ITodoListWebApiService todoListWebApiService, ILogger<TodoListController> logger)
    {
        this.todoListWebApiService = todoListWebApiService;
        this.logger = logger;
    }

    /// <summary>
    /// Displays the list of all to-do lists.
    /// </summary>
    /// <returns>The Index view with a list of to-do lists.</returns>
    public async Task<IActionResult> Index()
    {
        WebAppTodoListControllerLogging.IndexRequested(this.logger);

        // Fetch all to-do lists from the Web API service
        var todoListDtos = await this.todoListWebApiService.GetAllAsync();
        var viewModels = todoListDtos.Select(dto => new TodoListWebApiModel
        {
            Id = dto.Id,
            Title = dto.Title,
            Description = dto.Description ?? string.Empty,
            CreatedAt = dto.CreatedAt,
            UpdatedAt = dto.UpdatedAt,
        }).ToList();

        WebAppTodoListControllerLogging.IndexReturned(this.logger, viewModels.Count);
        return this.View(viewModels);
    }

    /// <summary>
    /// Displays the Add view for creating a new to-do list.
    /// </summary>
    /// <returns>The Add view.</returns>
    [HttpGet]
    public IActionResult Add()
    {
        WebAppTodoListControllerLogging.AddGetRequested(this.logger);
        return this.View();
    }

    /// <summary>
    /// Handles the POST request to add a new to-do list.
    /// </summary>
    /// <param name="model">The to-do list model from the form.</param>
    /// <returns>Redirects to Index on success, or redisplays the Add view on validation failure.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(TodoListWebApiModel model)
    {
        ArgumentNullException.ThrowIfNull(model);
        WebAppTodoListControllerLogging.AddPostRequested(this.logger);

        if (!this.ModelState.IsValid)
        {
            WebAppTodoListControllerLogging.AddPostModelInvalid(this.logger);

            // If validation fails, redisplay the form with errors
            return this.View(model);
        }

        var dto = new TodoListDto
        {
            Title = model.Title,
            Description = model.Description ?? string.Empty,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };

        _ = await this.todoListWebApiService.AddAsync(dto);
        WebAppTodoListControllerLogging.AddPostSucceeded(this.logger);

        // Redirect to the list after successful addition
        return this.RedirectToAction(nameof(this.Index));
    }

    /// <summary>
    /// Displays the Delete confirmation view for a to-do list.
    /// </summary>
    /// <param name="id">The ID of the to-do list to delete.</param>
    /// <returns>The Delete view or NotFound/BadRequest if not found or invalid.</returns>
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        WebAppTodoListControllerLogging.DeleteGetRequested(this.logger, id);

        if (!this.ModelState.IsValid)
        {
            WebAppTodoListControllerLogging.DeleteGetModelInvalid(this.logger, id);
            return this.BadRequest(this.ModelState);
        }

        var dto = await this.todoListWebApiService.GetByIdAsync(id);

        if (dto == null)
        {
            WebAppTodoListControllerLogging.DeleteGetNotFound(this.logger, id);
            return this.NotFound();
        }

        var model = new TodoListWebApiModel
        {
            Id = dto.Id,
            Title = dto.Title,
            Description = dto.Description ?? string.Empty,
            CreatedAt = dto.CreatedAt,
            UpdatedAt = dto.UpdatedAt,
        };

        WebAppTodoListControllerLogging.DeleteGetReturned(this.logger, id);
        return this.View(model);
    }

    /// <summary>
    /// Handles the POST request to confirm deletion of a to-do list.
    /// </summary>
    /// <param name="id">The ID of the to-do list to delete.</param>
    /// <returns>Redirects to Index on success, or BadRequest on validation failure.</returns>
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        WebAppTodoListControllerLogging.DeletePostRequested(this.logger, id);

        if (!this.ModelState.IsValid)
        {
            WebAppTodoListControllerLogging.DeletePostModelInvalid(this.logger, id);
            return this.BadRequest(this.ModelState);
        }

        _ = await this.todoListWebApiService.DeleteAsync(id);
        WebAppTodoListControllerLogging.DeletePostSucceeded(this.logger, id);
        return this.RedirectToAction(nameof(this.Index));
    }

    /// <summary>
    /// Displays the Edit view for a to-do list.
    /// </summary>
    /// <param name="id">The ID of the to-do list to edit.</param>
    /// <returns>The Edit view or NotFound/BadRequest if not found or invalid.</returns>
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        WebAppTodoListControllerLogging.EditGetRequested(this.logger, id);

        // Validate the ID parameter
        if (id <= 0)
        {
            WebAppTodoListControllerLogging.EditGetInvalidId(this.logger, id);
            return this.BadRequest("Invalid ID provided.");
        }

        // Check ModelState validity
        if (!this.ModelState.IsValid)
        {
            WebAppTodoListControllerLogging.EditGetModelInvalid(this.logger, id);
            return this.BadRequest(this.ModelState);
        }

        // Fetch the DTO from the service
        var dto = await this.todoListWebApiService.GetByIdAsync(id);
        if (dto == null)
        {
            WebAppTodoListControllerLogging.EditGetNotFound(this.logger, id);
            return this.NotFound($"TodoList with ID: {id} not found.");
        }

        // Map DTO to ViewModel
        var model = new TodoListWebApiModel
        {
            Id = dto.Id,
            Title = dto.Title,
            Description = dto.Description ?? string.Empty,
            CreatedAt = dto.CreatedAt,
            UpdatedAt = dto.UpdatedAt,
        };

        WebAppTodoListControllerLogging.EditGetReturned(this.logger, id);
        return this.View(model);
    }

    /// <summary>
    /// Handles the POST request to update a to-do list.
    /// </summary>
    /// <param name="model">The updated to-do list model from the form.</param>
    /// <returns>Redirects to Index on success, or redisplays the Edit view on validation failure.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(TodoListWebApiModel model)
    {
        ArgumentNullException.ThrowIfNull(model);
        WebAppTodoListControllerLogging.EditPostRequested(this.logger, model.Id);

        if (!this.ModelState.IsValid)
        {
            WebAppTodoListControllerLogging.EditPostModelInvalid(this.logger, model.Id);

            // If validation fails, redisplay the form with errors
            return this.View(model);
        }

        var dto = new TodoListDto
        {
            Id = model.Id,
            Title = model.Title,
            Description = model.Description ?? string.Empty,
            CreatedAt = model.CreatedAt,
            UpdatedAt = DateTime.UtcNow,
        };

        _ = await this.todoListWebApiService.UpdateAsync(dto);
        WebAppTodoListControllerLogging.EditPostSucceeded(this.logger, model.Id);

        // Redirect to the list after successful update
        return this.RedirectToAction(nameof(this.Index));
    }
}
