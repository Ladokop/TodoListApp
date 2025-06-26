using System.ComponentModel.DataAnnotations.Schema;

namespace TodoListApp.DataAccess.Entities
{
    /// <summary>
    /// Represents the base entity for all database entities in the application.
    /// Provides a common Id property and base constructors.
    /// </summary>
    public abstract class BaseEntity
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BaseEntity"/> class with a specified Id.
        /// </summary>
        /// <param name="id">The unique identifier for the entity.</param>
        protected BaseEntity(int id)
        {
            this.Id = id;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseEntity"/> class with the default Id value (0).
        /// </summary>
        protected BaseEntity()
        {
            this.Id = 0;
        }

        /// <summary>
        /// Gets or sets the unique identifier for the entity.
        /// </summary>
        [Column("id")]
        public int Id { get; set; }
    }
}
