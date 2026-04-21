using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using MvcMovie.Data;
using MvcMovie.Models;

var builder = WebApplication.CreateBuilder(args);

// Register MVC services.
builder.Services.AddControllersWithViews();
// Configure the app database context.
builder.Services.AddDbContext<MvcMovieContext>(options =>
{
    var sqlServerConnection = builder.Configuration.GetConnectionString("MvcMovieContext");
    var sqliteConnection =
        builder.Configuration.GetConnectionString("MvcMovieSqliteContext")
        ?? "Data Source=MvcMovie.db";

    // Prefer SQL Server when it is reachable; otherwise fall back to SQLite.
    if (CanConnectToSqlServer(sqlServerConnection))
    {
        options.UseSqlServer(sqlServerConnection);
    }
    else
    {
        options.UseSqlite(sqliteConnection);
    }
});

var app = builder.Build();

// Ensure the database exists and seed initial data at startup.
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    using var context = services.GetRequiredService<MvcMovieContext>();
    context.Database.EnsureCreated();
    SeedData.Initialize(services);
}

if (!app.Environment.IsDevelopment())
{
    // Use a user-friendly error page and enforce HSTS outside development.
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Standard ASP.NET Core middleware pipeline.
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

// Performs a lightweight SQL Server connectivity check.
static bool CanConnectToSqlServer(string? connectionString)
{
    if (string.IsNullOrWhiteSpace(connectionString))
    {
        return false;
    }

    try
    {
        using var connection = new SqlConnection(connectionString);
        connection.Open();
        return true;
    }
    catch
    {
        return false;
    }
}
