using Amazon.Lambda.AspNetCoreServer.Hosting;
using BookmarkVault.Core.Interfaces;
using BookmarkVault.Infrastructure.Data;
using BookmarkVault.Infrastructure.Repositories;
using BookmarkVault.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ── AWS Lambda Hosting ────────────────────────────────────────────
builder.Services.AddAWSLambdaHosting(LambdaEventSource.HttpApi);

// ── Database ──────────────────────────────────────────────────────
// On Lambda, SQLite writes to /tmp (the only writable path).
// Locally, it writes to the project directory.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=bookmarkvault.db";

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

// ── Dependency Injection: Repositories ────────────────────────────
builder.Services.AddScoped<IBookmarkRepository, BookmarkRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ITagRepository, TagRepository>();

// ── Dependency Injection: Services ────────────────────────────────
builder.Services.AddScoped<IBookmarkService, BookmarkService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ITagService, TagService>();

// ── Controllers & Swagger ─────────────────────────────────────────
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Bookmark Vault API",
        Version = "v1",
        Description = "A RESTful API for saving, tagging, categorizing, and searching web bookmarks."
    });
});

var app = builder.Build();

// ── Auto-create database on startup ───────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    if (db.Database.IsRelational())
    {
        db.Database.Migrate();
    }
    else
    {
        db.Database.EnsureCreated();
    }
}

// ── Middleware pipeline ───────────────────────────────────────────
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.MapControllers();

app.Run();

// Make the implicit Program class accessible for integration tests
public partial class Program { }
