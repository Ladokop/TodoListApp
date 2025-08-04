using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using TodoListApp.DataAccess.Data;

namespace TodoListApp.Test;

public class TodoListDatabaseTests
{
    [Fact]
    public void ShouldGetAllFromDatabase()
    {
        //Arrange
        var options = new DbContextOptionsBuilder<TodoListDbContext>()
            .UseInMemoryDatabase(databaseName: "TodoListTestDatabase")
            .Options;
        var mockLogger = new Mock<ILogger<TodoListDbContext>>();
        using var context = new TodoListDbContext(options);
    }
}
