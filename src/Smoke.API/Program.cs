using Smoke.API.Endpoints;
using Smoke.Infrastructure.Repositories;
using Smoke.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Smoke.Infrastructure.Context;
using DotNetEnv;
using Scalar.AspNetCore;

Env.Load(Path.Combine(Directory.GetCurrentDirectory(), "..", "..", ".env"));
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
var dbHost = Environment.GetEnvironmentVariable("POSTGRES_HOST") ?? "localhost";
var dbPort = Environment.GetEnvironmentVariable("POSTGRES_PORT") ?? "5432";
var dbName = Environment.GetEnvironmentVariable("POSTGRES_DB");
var dbUser = Environment.GetEnvironmentVariable("POSTGRES_USER");
var dbPass = Environment.GetEnvironmentVariable("POSTGRES_PASSWORD");
var connectionString = $"Host={dbHost};Port={dbPort};Database={dbName};Username={dbUser};Password={dbPass}";


builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddScoped<IGameRepository, GameRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<Smoke.Application.UseCases.Games.CreateGame.CreateGameUseCase>();
builder.Services.AddScoped<Smoke.Application.UseCases.Games.GetAllGames.GetAllGamesUseCase>();
builder.Services.AddScoped<Smoke.Application.UseCases.Games.GetGame.GetGameUseCase>();
builder.Services.AddScoped<Smoke.Application.UseCases.Games.DeleteGame.DeleteGameUseCase>();
builder.Services.AddScoped<Smoke.Application.UseCases.Games.UpdateGame.UpdateGameUseCase>();
builder.Services.AddScoped<Smoke.Application.UseCases.Games.SearchGame.SearchGameUseCase>();
builder.Services.AddScoped<Smoke.Application.UseCases.Games.GetGamesByCategory.GetGamesByCategoryUseCase>();
builder.Services.AddScoped<Smoke.Application.UseCases.Categories.GetCategory.GetCategoryUseCase>();
builder.Services.AddScoped<Smoke.Application.UseCases.Categories.CreateCategory.CreateCategoryUseCase>();
builder.Services.AddScoped<Smoke.Application.UseCases.Categories.DeleteCategory.DeleteCategoryUseCase>();
builder.Services.AddScoped<Smoke.Application.UseCases.Categories.GetAllCategories.GetAllCategoryUseCase>();




var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}
app.MapGameEndpoints();
app.MapCategoryEndpoints();
app.Run();
