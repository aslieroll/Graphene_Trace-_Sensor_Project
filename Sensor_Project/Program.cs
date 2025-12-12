using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Sensor_Project.Data;
using Sensor_Project.Models;

var builder = WebApplication.CreateBuilder(args);

// 1. Database Service Configuration
// Using SQLite as requested in the requirements.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=app.db"));

// 2. Cookie Authentication Configuration
builder.Services.AddAuthentication("CookieAuth")
    .AddCookie("CookieAuth", options =>
    {
        options.Cookie.Name = "GrapheneTrace.Auth";
        options.LoginPath = "/Account/Login";         // Redirect here if user is not logged in
        options.AccessDeniedPath = "/Account/AccessDenied"; // Redirect here if user doesn't have permission
    });

// Add services to the container (MVC Controller and Views)
builder.Services.AddControllersWithViews();

var app = builder.Build();

// 3. SEEDING (Database Initialization)
// Creates the database and adds default users if they don't exist.
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AppDbContext>();

        // Call the seeder class to populate data
        Sensor_Project.Data.DbSeeder.Seed(context);
    }
    catch (Exception ex)
    {
        // Log the error to the console instead of crashing the app
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while creating/seeding the database.");
    }
}

// 4. Middleware Pipeline Configuration
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // Enables serving static files like CSS, JS, Images

app.UseRouting();

app.UseAuthentication(); // Verifies who the user is
app.UseAuthorization();  // Verifies what the user is allowed to do

// Default route pattern: Controller/Action/Id
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");


app.Run();