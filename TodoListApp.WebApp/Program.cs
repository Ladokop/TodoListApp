using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TodoListApp.DataAccess.Data;
using TodoListApp.Services.Implementations;
using TodoListApp.Services.Interfaces;
using TodoListApp.WebApp.Areas.Identity.Data;
using UsersDbContext = TodoListApp.WebApp.Areas.Identity.Data.UsersDbContext;

namespace TodoListApp.WebApp;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        _ = builder.Services.AddControllersWithViews();
        _ = builder.Services.AddRazorPages();

        _ = builder.Services.AddRazorPages(options =>
        {
            _ = options.Conventions.AuthorizeFolder("/TodoLists");
        });

        _ = builder.Services.AddHttpClient<ITodoListWebApiService, TodoListWebApiService>(client =>
        {
            client.BaseAddress = new Uri(builder.Configuration["BaseUrl"] ?? throw new InvalidOperationException("TodoListApiBaseUrl configuration not found"));
        });

        _ = builder.Services.AddHttpClient<ITodoTaskWebApiService, TodoTaskWebApiService>(client =>
        {
            client.BaseAddress = new Uri(builder.Configuration["BaseUrl"] ?? throw new InvalidOperationException("TodoTaskApiBaseUrl configuration not found"));
        });

        _ = builder.Services.AddDbContext<UsersDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("UsersDbConnection") ?? throw new InvalidOperationException("DefaultConnection configuration not found")));

        _ = builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
            .AddEntityFrameworkStores<UsersDbContext>();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            _ = app.UseExceptionHandler("/Home/Error");

            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            _ = app.UseHsts();
        }

        _ = app.UseHttpsRedirection();
        _ = app.UseStaticFiles();
        _ = app.MapRazorPages();

        _ = app.UseRouting();

        _ = app.UseAuthentication();
        _ = app.UseAuthorization();

        _ = app.MapControllerRoute(
            name: "default",
            pattern: "{controller=TodoList}/{action=Index}/{id?}");

        app.Run();
    }
}
