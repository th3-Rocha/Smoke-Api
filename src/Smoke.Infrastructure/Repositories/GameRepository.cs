using Smoke.Domain.Repositories;
using Smoke.Domain.Entities;
using Smoke.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;


namespace Smoke.Infrastructure.Repositories;

public class GameRepository(AppDbContext context) : IGameRepository
{
    public async Task<Game?> GetGamesAsync(decimal? minPrice, decimal? maxPrice, string? sortBy, int? take)
    {
        IQueryable<Game?> query = context.Games;
        return await query.ToListAsync();
        ///fazser toda a questao da querrable

    }
    public async Task<Game?> GetByIdAsync(Guid id)
    {
        return await context.Games.FindAsync(id);
    }
    public async Task<IEnumerable<Game?>> GetAllAsync()
    {
        IQueryable<Game?> query = context.Games;

        return await query.ToListAsync();
    }
    //criar o que usa querryable sla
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
