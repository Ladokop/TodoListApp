using System.ComponentModel.DataAnnotations.Schema;

namespace TodoListApp.DAL.Entities
{
    /// <summary>
    /// Represents the base entity for all database entities, providing a primary key identifier.
    /// </summary>
    public abstract class BaseEntity
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BaseEntity"/> class with the specified identifier.
        /// </summary>
        /// <param name="id">The unique identifier for the entity.</param>
        protected BaseEntity(int id)
        {
            this.Id = id;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseEntity"/> class with a default identifier of 0.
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
