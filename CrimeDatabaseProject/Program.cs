using CrimeDatabaseProject.Data;
using CrimeDatabaseProject.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Secure configuration: prefer an environment variable for the connection string.
// This avoids committing secrets to source control. If the env var is not present,
// fall back to the configured connection string (e.g. appsettings.Development.json).
var connectionString = Environment.GetEnvironmentVariable("CRIMECONTEXT_CONNECTIONSTRING")
    ?? builder.Configuration.GetConnectionString("CrimeContext");

builder.Services.AddDbContext<CrimeContext>(options =>
    options.UseSqlServer(connectionString));

// Register application services for better separation and testability
builder.Services.AddScoped<ICrimeService, CrimeService>();

var app = builder.Build();

// Ensure database exists and schema is created
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<CrimeContext>();
        context.Database.EnsureCreated();
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while creating the database.");
        throw;
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Crimes}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
