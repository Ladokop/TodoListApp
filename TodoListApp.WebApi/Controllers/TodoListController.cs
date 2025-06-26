using Microsoft.AspNetCore.Mvc;
using TodoListApp.Services.Interfaces;
using TodoListApp.WebApi.Models.DTOs;
using TodoListApp.WebApi.Models.Models;

namespace TodoListApp.WebApi.Controllers;

/// <summary>
/// API controller for managing to-do lists.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TodoListController : ControllerBase
{
    private readonly ITodoListDatabaseService todoListDatabaseService;
    private readonly ILogger<TodoListController> logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoListController"/> class.
    /// </summary>
    /// <param name="todoListDatabaseService">The service for to-do list database operations.</param>
    public TodoListController(ITodoListDatabaseService todoListDatabaseService, ILogger<TodoListController> logger)
    {
        this.todoListDatabaseService = todoListDatabaseService;
        this.logger = logger;
    }

    /// <summary>
    /// Gets all to-do lists.
    /// </summary>
    /// <returns>A list of to-do list models.</returns>
    [HttpGet]
    [Produces("application/json")]
    public async Task<ActionResult<IEnumerable<TodoListModel>>> GetAll()
    {
        var todoLists = await this.todoListDatabaseService.GetAllAsync();
        var models = todoLists.Select(t => new TodoListModel
        {
            Id = t.Id,
            Title = t.Title,
            Description = t.Description,
            CreatedAt = t.CreatedAt,
            UpdatedAt = t.UpdatedAt,
        });
        return this.Ok(models);
    }

    /// <summary>
    /// Adds a new to-do list.
    /// </summary>
    /// <param name="model">The to-do list model to add.</param>
    /// <returns>The created to-do list model.</returns>
    [HttpPost]
    [Consumes("application/json")]
    [Produces("application/json")]
    public async Task<ActionResult<TodoListModel>> Add([FromBody] TodoListModel model)
    {
        if (model == null)
        {
            return this.BadRequest("Request body is null.");
        }

        if (string.IsNullOrWhiteSpace(model.Title))
        {
            this.ModelState.AddModelError(nameof(model.Title), "Title is required.");
            return this.ValidationProblem(this.ModelState);
        }

        try
        {
            var todoList = new TodoListDto
            {
                Title = model.Title,
                Description = model.Description,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            };

            var created = await this.todoListDatabaseService.AddAsync(todoList);

            var resultModel = new TodoListModel
            {
                Id = created.Id,
                Title = created.Title,
                Description = created.Description,
                CreatedAt = created.CreatedAt,
                UpdatedAt = created.UpdatedAt,
            };

            return this.CreatedAtAction(nameof(this.GetAll), new { id = resultModel.Id }, resultModel);
        }
        catch (Exception)
        {
            return this.StatusCode(500, "An unexpected error occurred.");
            throw;
        }
    }

    /// <summary>
    /// Deletes an existing to-do list by its identifier.
    /// </summary>
    /// <param name="id">The identifier of the to-do list to delete.</param>
    /// <returns>No content if deleted; NotFound if not found; InternalServerError if unexpected error.</returns>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (id <= 0)
        {
            return this.BadRequest("Invalid to-do list id.");
        }

        try
        {
            var deleted = await this.todoListDatabaseService.DeleteAsync(id);
            if (!deleted)
            {
                return this.NotFound($"To-do list with id {id} not found.");
            }

            return this.NoContent();
        }
        catch (Exception)
        {
            return this.StatusCode(500, "An unexpected error occurred.");
            throw;
        }
    }

    /// <summary>
    /// Updates an existing to-do list's data.
    /// </summary>
    /// <param name="id">The identifier of the to-do list to update.</param>
    /// <param name="model">The updated to-do list model.</param>
    /// <returns>The updated to-do list model, or a meaningful status code if not found or error.</returns>
    [HttpPut("{id:int}")]
    [Consumes("application/json")]
    [Produces("application/json")]
    public async Task<ActionResult<TodoListModel>> Update(int id, [FromBody] TodoListModel model)
    {
        if (model == null)
        {
            return this.BadRequest("Request body is null.");
        }

        if (id != model.Id)
        {
            return this.BadRequest("Id in URL does not match Id in body.");
        }

        if (string.IsNullOrWhiteSpace(model.Title))
        {
            this.ModelState.AddModelError(nameof(model.Title), "Title is required.");
            return this.ValidationProblem(this.ModelState);
        }

        try
        {
            var todoList = new TodoListDto
            {
                Id = model.Id,
                Title = model.Title,
                Description = model.Description,
                CreatedAt = model.CreatedAt,
                UpdatedAt = DateTime.UtcNow,
            };

            var updated = await this.todoListDatabaseService.UpdateAsync(todoList);

            if (updated == null)
            {
                return this.NotFound($"To-do list with id {id} not found.");
            }

            var resultModel = new TodoListModel
            {
                Id = updated.Id,
                Title = updated.Title,
                Description = updated.Description,
                CreatedAt = updated.CreatedAt,
                UpdatedAt = updated.UpdatedAt,
            };

            return this.Ok(resultModel);
        }
        catch (Exception)
        {
            return this.StatusCode(500, "An unexpected error occurred.");
            throw;
        }
    }
}
