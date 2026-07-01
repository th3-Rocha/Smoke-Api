using Smoke.Domain.Repositories;
namespace Smoke.Application.UseCases.Games.UpdateGame;

public class UpdateGameUseCase(IGameRepository gameRepository)
{
    public async Task<UpdateGameOutput> ExecuteAsync(UpdateGameInput updateGameInput)
    {
        var gameItem = await gameRepository.GetByIdAsync(updateGameInput.Id) ?? throw new Exception("not found");

        if (updateGameInput.Title is not null)
        {
            gameItem.ChangeTitle(updateGameInput.Title);
        }
        if (updateGameInput.Price is int gamePriceInt)
        {
            gameItem.ChangePrice(gamePriceInt);
        }
        if (updateGameInput.Rating is int gameRatingInt)
        {
            gameItem.ChangeRating(gameRatingInt);
        }
        if (updateGameInput.Downloads is int gameDownloadsInt)
        {
            gameItem.ChangeDownloads(gameDownloadsInt);
        }
        if (updateGameInput.CoverUrl is not null)
        {
            gameItem.ChangeUrl(updateGameInput.CoverUrl);
        }
        if (updateGameInput.CateogryId is Guid catId)
        {
            gameItem.ChangeCategoryID(catId);
        }

        await gameRepository.UpdateAsync(gameItem);


        return new UpdateGameOutput(gameItem.Id, gameItem.Title, gameItem.Price, gameItem.Rating, gameItem.Downloads, gameItem.CoverUrl, gameItem.CategoryId);
    }
}
