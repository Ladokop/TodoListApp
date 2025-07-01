using Microsoft.EntityFrameworkCore;
using TodoListApp.DataAccess.Data;
using TodoListApp.Services.Implementations;
using TodoListApp.Services.Interfaces;

namespace TodoListApp.WebApi;

internal static class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        _ = builder.Services.AddControllers();

        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        _ = builder.Services.AddEndpointsApiExplorer();
        _ = builder.Services.AddSwaggerGen();

        // Register the DbContext with dependency injection
        _ = builder.Services.AddDbContext<TodoListDbContext>(options =>
            options.UseSqlServer(
                builder.Configuration.GetConnectionString("DefaultConnection"))) ?? throw new InvalidOperationException("Failed to register TodoListDbContext with dependency injection or connection not found");

        // Register the database service with dependency injection
        _ = builder.Services.AddScoped<ITodoListDatabaseService, TodoListDatabaseService>();

        // Register the task database service with dependency injection
        _ = builder.Services.AddScoped<ITodoTaskDatabaseService, TodoTaskDatabaseService>();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            _ = app.UseSwagger();
            _ = app.UseSwaggerUI();
        }

        _ = app.UseHttpsRedirection();

        _ = app.UseAuthorization();

        _ = app.MapControllers();

        app.Run();
    }
}
