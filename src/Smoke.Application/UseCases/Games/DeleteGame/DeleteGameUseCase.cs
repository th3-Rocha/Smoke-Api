
using Smoke.Domain.Repositories;
using Somoke.Application.UseCases.Games.DeleteGame;


namespace Smoke.Application.UseCases.Games.DeleteGame;


public class CreateGameUseCase(IGameRepository gameRepository)
{
    public async Task<DeleteGameOutput> ExecuteAsync(DeleteGameInput input)
    {
        var gameItem = await gameRepository.GetByIdAsync(input.Id) ?? throw new Exception("not found");
        await gameRepository.DeleteAsync(gameItem);
        return new DeleteGameOutput(gameItem.Id);
    }
}
