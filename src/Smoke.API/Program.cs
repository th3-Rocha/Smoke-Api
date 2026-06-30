using Smoke.API.Endpoints;
using Smoke.Infrastructure.Repositories;
using Smoke.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Smoke.Infrastructure.Context;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
{

    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddScoped<IGameRepository, GameRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
var app = builder.Build();
app.MapGameEndpoints();

app.Run();
