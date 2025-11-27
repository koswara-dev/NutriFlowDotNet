using Microsoft.EntityFrameworkCore;
using NutriFlow.Data;
using NutriFlow.Middleware;
using NutriFlow.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Add DbContext and services
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ??
    "Server=103.164.191.212;Database=NUTRIFLOWDEV;User Id=peserta;Password=JuaraCoding45;TrustServerCertificate=True;";

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<NutriFlow.Services.IUserService, NutriFlow.Services.UserService>();
builder.Services.AddScoped<NutriFlow.Services.IStatisticsService, NutriFlow.Services.StatisticsService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Use global exception middleware
app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// Seed data if empty
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    if (!db.Users.Any())
    {
        db.Users.AddRange(new[]
        {
            new User { Username = "alice", FullName = "Alice Johnson", Email = "alice@example.com", IsActive = true, CreatedAt = DateTime.UtcNow },
            new User { Username = "bob", FullName = "Bob Smith", Email = "bob@example.com", IsActive = false, CreatedAt = DateTime.UtcNow },
            new User { Username = "carol", FullName = "Carol Lee", Email = "carol@example.com", IsActive = true, CreatedAt = DateTime.UtcNow },
            new User { Username = "dave", FullName = "Dave Brown", Email = "dave@example.com", IsActive = true, CreatedAt = DateTime.UtcNow },
            new User { Username = "eve", FullName = "Eve Davis", Email = "eve@example.com", IsActive = false, CreatedAt = DateTime.UtcNow }
        });
        db.SaveChanges();
    }
}

app.Run();
