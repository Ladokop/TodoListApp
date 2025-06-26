namespace TodoListApp.WebApi.Models.Models;

/// <summary>
/// Provides a base model with a unique identifier for derived data models.
/// </summary>
public abstract class AbstractModel
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AbstractModel"/> class with a default identifier of 0.
    /// </summary>
    protected AbstractModel()
    {
        this.Id = 0;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="AbstractModel"/> class with the specified identifier.
    /// </summary>
    /// <param name="id">The unique identifier for the model.</param>
    protected AbstractModel(int id)
    {
        this.Id = id;
    }

    /// <summary>
    /// Gets or sets the unique identifier for the model.
    /// </summary>
    public int Id { get; set; }
}
