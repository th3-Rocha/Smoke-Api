using Smoke.Domain.Entities;
using Smoke.Domain.Repositories;
using Somoke.Application.UseCases.Games.CreateGame;


namespace Smoke.Application.UseCases.Games.CreateGame;



public class CreateGameUseCase(IGameRepository gameRepository)
{
    public async Task<CreateGameOutput> ExecuteAsync(CreateGameInput createGameInput)
    {
        var gameItem = new Game(createGameInput.Title);
        await gameRepository.AddAsync(gameItem);
        return new CreateGameOutput(gameItem.Id, gameItem.Title);
    }
}
