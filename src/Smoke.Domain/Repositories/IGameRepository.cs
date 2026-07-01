using Smoke.Domain.Entities;

namespace Smoke.Domain.Repositories;

public interface IGameRepository
{
    Task<Game?> GetByIdAsync(Guid Id);
    Task<IEnumerable<Game>> GetAllAsync();
    Task<IEnumerable<Game>> GetAllFromCategoryAsync(Guid CategoryId);
    Task<IEnumerable<Game>> GetGamesAsync(decimal? minPrice, decimal? maxPrice, string? sortBy, int take, int page = 1);
    Task AddAsync(Game game);
    Task UpdateAsync(Game game);
    Task DeleteAsync(Game game);
}
