
using Smoke.Domain.Repositories;
using Smoke.Application.UseCases.Games.GetAllGames;

namespace Smoke.Application.UseCases.Games.GetAllGames;

public class GetAllGamesUseCase(IGameRepository gameRepository)
{
    public async Task<GetAllGamesOutput> ExecuteAsync()
    {
        var gameItems = await gameRepository.GetAllAsync() ?? throw new Exception("not found");


        var gameOutputs = gameItems.Select(game => new GameItemOutput(
                game.Id,
                game.Title,
                game.CoverUrl,
                game.Price
            )).ToList();

        return new GetAllGamesOutput(gameOutputs);
    }
}
