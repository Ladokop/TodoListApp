using Microsoft.AspNetCore.Mvc;
using TodoListApp.WebApi.Models;
using TodoListApp.WebApi.Services;

namespace TodoListApp.WebApi.Controllers;

/// <summary>
/// API controller for managing to-do lists.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TodoListController : ControllerBase
{
    private readonly ITodoListDatabaseService todoListDatabaseService;

    /// <summary>
    /// Initializes a new instance of the <see cref="TodoListController"/> class.
    /// </summary>
    /// <param name="todoListDatabaseService">The service for to-do list database operations.</param>
    public TodoListController(ITodoListDatabaseService todoListDatabaseService)
    {
        this.todoListDatabaseService = todoListDatabaseService;
    }

    /// <summary>
    /// Gets all to-do lists.
    /// </summary>
    /// <returns>A list of to-do list models.</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TodoListModel>>> GetAll()
    {
        var todoLists = await this.todoListDatabaseService.GetAllAsync();
        var models = todoLists.Select(t => new TodoListModel
        {
            Id = t.Id,
            Title = t.Title,
            CreatedAt = t.CreatedAt,
        });
        return this.Ok(models);
    }
}
