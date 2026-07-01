using Smoke.Domain.Repositories;
using Smoke.Application.DTOs;
namespace Smoke.Application.UseCases.Games.GetGamesByCategory;


public class GetGamesByCategoryUseCase(IGameRepository gameRepository)
{
    public async Task<GetGamesByCategoryOutput> ExecuteAsync(GetGamesByCategoryInput getGamesByCategoryInput)
    {
        var gameItems = await gameRepository.GetAllFromCategoryAsync(getGamesByCategoryInput.CategoryId) ?? throw new Exception("not found");
        var gameOutputs = gameItems.Select(game => new GameItemOutput(
                game.Id,
                game.Title,
                game.CoverUrl,
                game.Price
            )).ToList();
        return new GetGamesByCategoryOutput(gameOutputs);
    }
}
