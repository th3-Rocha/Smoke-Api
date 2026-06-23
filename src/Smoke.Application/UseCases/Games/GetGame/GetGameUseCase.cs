using Smoke.Domain.Entities;
using Smoke.Domain.Repositories;
using Smoke.Application.UseCases.Games.GetGame;

namespace Smoke.Application.UseCases.Games.GetGame;


public class GetGameUseCase(IGameRepository gameRepository)
{
    public async Task<GetGameOutput> ExecuteAsync(GetGameInput getGameInput)
    {
        var gameItem = await gameRepository.GetByIdAsync(getGameInput.Id) ?? throw new Exception("not found");

        return new GetGameOutput(gameItem.Id, gameItem.Title, gameItem.Price, gameItem.Rating, gameItem.Downloads, gameItem.CoverUrl);
    }
}
