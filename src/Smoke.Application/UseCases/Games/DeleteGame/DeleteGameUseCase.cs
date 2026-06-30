
using Smoke.Domain.Repositories;
using Somoke.Application.UseCases.Games.DeleteGame;


namespace Smoke.Application.UseCases.Games.DeleteGame;


public class DeleteGameUseCase(IGameRepository gameRepository)
{
    public async Task<DeleteGameOutput> ExecuteAsync(DeleteGameInput deleteGameInput)
    {
        var gameItem = await gameRepository.GetByIdAsync(deleteGameInput.Id) ?? throw new Exception("not found");
        await gameRepository.DeleteAsync(gameItem);
        return new DeleteGameOutput(gameItem.Id);
    }
}
