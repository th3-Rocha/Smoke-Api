using Smoke.Domain.Repositories;
using Smoke.Domain.Entities;
using Smoke.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;


namespace Smoke.Infrastructure.Repositories;

public class GameRepository(AppDbContext context) : IGameRepository
{
    public async Task<IEnumerable<Game>> GetGamesAsync(decimal? minPrice, decimal? maxPrice, string? sortBy, int take, int page = 1)
    {
        IQueryable<Game> query = context.Games;

        if (minPrice.HasValue)
        {
            query = query.Where(g => g.Price >= minPrice.Value);
        }
        if (maxPrice.HasValue)
        {
            query = query.Where(g => g.Price <= maxPrice.Value);
        }


        query = sortBy?.ToLower() switch
        {
            "title" => query.OrderBy(g => g.Title),
            "price" => query.OrderBy(g => g.Price),
            "pricedesc" => query.OrderByDescending(g => g.Price),
            _ => query.OrderBy(g => g.Id)
        };

        int skip = (page - 1) * take;

        query = query.Skip(skip).Take(take);


        return await query.ToListAsync();
    }
    public async Task<IEnumerable<Game>> GetAllFromCategoryAsync(Guid CategoryId)
    {
        IQueryable<Game> query = context.Games;
        query = query.Where(g => g.CategoryId == CategoryId);
        return await query.ToListAsync();
    }

    public async Task<Game?> GetByIdAsync(Guid id)
    {
        return await context.Games.FindAsync(id);
    }
    public async Task<IEnumerable<Game>> GetAllAsync()
    {
        IQueryable<Game> query = context.Games;

        return await query.ToListAsync();
    }
    public async Task AddAsync(Game game)
    {
        context.Games.Add(game);
        await context.SaveChangesAsync();
    }
    public async Task UpdateAsync(Game game)
    {
        context.Games.Update(game);
        await context.SaveChangesAsync();
    }
    public async Task DeleteAsync(Game game)
    {
        context.Games.Remove(game);
        await context.SaveChangesAsync();
    }
}
