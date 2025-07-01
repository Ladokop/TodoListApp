using Microsoft.AspNetCore.Mvc;
using TodoListApp.Services.Interfaces;
using TodoListApp.WebApi.Models.DTOs;

namespace TodoListApp.WebApi.Controllers;

/// <summary>
/// API controller for managing to-do tasks.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TodoTaskController : ControllerBase
{
    private readonly ITodoTaskDatabaseService todoTaskDatabaseService;
    private readonly ILogger<TodoTaskController> logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoTaskController"/> class.
    /// </summary>
    public TodoTaskController(ITodoTaskDatabaseService todoTaskDatabaseService, ILogger<TodoTaskController> logger)
    {
        this.todoTaskDatabaseService = todoTaskDatabaseService;
        this.logger = logger;
    }

    /// <summary>
    /// Gets all tasks for a specific to-do list.
    /// </summary>
    [HttpGet("list/{todoListId:int}")]
    public async Task<ActionResult<IEnumerable<TodoTaskDto>>> GetAllByTodoListId(int todoListId)
    {
        var tasks = await this.todoTaskDatabaseService.GetAllByTodoListIdAsync(todoListId);
        return this.Ok(tasks);
    }

    /// <summary>
    /// Gets a task by its identifier.
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<TodoTaskDto>> GetById(int id)
    {
        var task = await this.todoTaskDatabaseService.GetByIdAsync(id);
        if (task == null)
        {
            return this.NotFound();
        }

        return this.Ok(task);
    }

    /// <summary>
    /// Adds a new to-do task.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<TodoTaskDto>> Add([FromBody] TodoTaskDto dto)
    {
        if (dto == null)
        {
            return this.BadRequest("Request body is null.");
        }
        if (string.IsNullOrWhiteSpace(dto.Title))
        {
            this.ModelState.AddModelError(nameof(dto.Title), "Title is required.");
            return this.ValidationProblem(this.ModelState);
        }

        // Optionally validate TodoListId, DueDate, etc.
        var created = await this.todoTaskDatabaseService.AddAsync(dto);
        return this.CreatedAtAction(nameof(this.GetById), new { id = created.Id }, created);
    }

    /// <summary>
    /// Deletes a to-do task by its identifier.
    /// </summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (id <= 0)
        {
            return this.BadRequest("Invalid task id.");
        }

        var deleted = await this.todoTaskDatabaseService.DeleteAsync(id);
        if (!deleted)
        {
            return this.NotFound($"Task with id {id} not found.");
        }

        return this.NoContent();
    }

    /// <summary>
    /// Updates an existing to-do task.
    /// </summary>
    [HttpPut("{id:int}")]
    public async Task<ActionResult<TodoTaskDto>> Update(int id, [FromBody] TodoTaskDto dto)
    {
        if (dto == null)
        {
            return this.BadRequest("Request body is null.");
        }

        if (id != dto.Id)
        {
            return this.BadRequest("Id in URL does not match Id in body.");
        }

        if (string.IsNullOrWhiteSpace(dto.Title))
        {
            this.ModelState.AddModelError(nameof(dto.Title), "Title is required.");
            return this.ValidationProblem(this.ModelState);
        }

        var updated = await this.todoTaskDatabaseService.UpdateAsync(dto);
        if (updated == null)
        {
            return this.NotFound($"Task with id {id} not found.");
        }

        return this.Ok(updated);
    }
}
