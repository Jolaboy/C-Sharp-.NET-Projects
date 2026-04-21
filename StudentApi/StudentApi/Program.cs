using Microsoft.EntityFrameworkCore;
using StudentApi.Data;

var builder = WebApplication.CreateBuilder(args);

// --------------------------------------------------------
// 1. Add services to the container (Dependency Injection).
// --------------------------------------------------------

// Add controllers support (for attribute-routed APIs).
builder.Services.AddControllers();

// Add Swagger/OpenAPI support.
// This generates the OpenAPI document and the Swagger UI.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register ApplicationDbContext with PostgreSQL provider.
// We read the connection string from appsettings.json via configuration.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    // "DefaultConnection" must match the key in appsettings.json
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

    // UseNpgsql tells EF Core to use PostgreSQL via Npgsql provider.
    options.UseNpgsql(connectionString);
});

var app = builder.Build();

// --------------------------------------------------------
// 2. Configure the HTTP request pipeline.
// --------------------------------------------------------

// In development, expose Swagger UI for interactive API testing.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();      // Generates JSON/OpenAPI
    app.UseSwaggerUI();    // Serves the visual UI
}

// Redirect HTTP to HTTPS only when an HTTPS port is configured.
var httpsPort = builder.Configuration["HTTPS_PORT"] ?? builder.Configuration["ASPNETCORE_HTTPS_PORT"];
if (!string.IsNullOrWhiteSpace(httpsPort))
{
    app.UseHttpsRedirection();
}

// Add authorization middleware (can be extended later).
app.UseAuthorization();

// Map controller endpoints (attribute-routed controllers).
app.MapControllers();

app.MapGet("/", () => Results.Redirect("/swagger"));

app.Run();