using Microsoft.EntityFrameworkCore;
using Template.Data;
using Template.Repositories;
using Serilog;
using Template.Repositories.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Create and configure global Serilog logger
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console() // Write log events to the console
    .WriteTo.File("logs/app-.log", rollingInterval: RollingInterval.Day) // Write logs to file
    .CreateLogger();
// Register Serilog as the logging provider for ASP.NET Core
// All ILogger<T> logs will be routed through Serilog
builder.Host.UseSerilog();

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// AppDbContext is registered in the DI container (with Scoped lifetime) 
// The DI container automatically creates one instance per HTTP request and injects it into constructors that need it
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
// IUserRepository is registered in the DI container (with Scoped lifetime)
// When a constructor asks for IUserRepository, ASP.NET will provide an instance of UserRepository
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ITenantRepository, TenantRepository>();

var app = builder.Build();

// Enable Swagger UI in development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Redirect HTTP to HTTPS
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
