
using Smoke.Domain.Repositories;
using Smoke.Application.DTOs;

namespace Smoke.Application.UseCases.Games.SearchGame;


public class SearchGameUseCase(IGameRepository gameRepository)
{
    public async Task<SearchGameOutput> ExecuteAsync(SearchGameInput searchGameInput)
    {
        var gameItems = await gameRepository.GetGamesAsync(searchGameInput.minPrice, searchGameInput.maxPrice, searchGameInput.sortBy, searchGameInput.take, searchGameInput.page) ?? throw new Exception("not found");
        var gameOutputs = gameItems.Select(game => new GameItemOutput(
                game.Id,
                game.Title,
                game.CoverUrl,
                game.Price
            )).ToList();
        return new SearchGameOutput(gameOutputs);
    }
}
