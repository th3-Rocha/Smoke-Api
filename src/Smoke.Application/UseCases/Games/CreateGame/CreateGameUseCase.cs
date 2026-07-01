using Smoke.Domain.Entities;
using Smoke.Domain.Repositories;

namespace Smoke.Application.UseCases.Games.CreateGame;

public class CreateGameUseCase(IGameRepository gameRepository)
{
    public async Task<CreateGameOutput> ExecuteAsync(CreateGameInput input)
    {
        // Usando parâmetros nomeados: agora é impossível o preço cair no lugar errado!
        var gameItem = new Game(
            title: input.Title,
            categoryId: input.CategoryId,
            coverUrl: input.CoverUrl,
            price: input.Price,
            rating: input.Rating,
            downloads: input.Downloads
        );

        await gameRepository.AddAsync(gameItem);

        return new CreateGameOutput(gameItem.Id, gameItem.Title);
    }
}
