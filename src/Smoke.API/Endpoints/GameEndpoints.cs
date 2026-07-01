using Smoke.Application.UseCases.Games.CreateGame;
using Smoke.Application.UseCases.Games.GetAllGames;
using Smoke.Application.UseCases.Games.GetGame;
using Smoke.Application.UseCases.Games.DeleteGame;
using Smoke.Application.UseCases.Games.UpdateGame;
using Smoke.Application.UseCases.Games.GetGamesByCategory;
using Smoke.Application.UseCases.Games.SearchGame;

namespace Smoke.API.Endpoints;

public static class GameEndpoints
{
    public record UpdateGameRequest(string? Title, int? Price, int? Rating, int? Downloads, string? CoverUrl, Guid? CategoryId);
    public static void MapGameEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/categories/{id:guid}/games", async (Guid id, GetGamesByCategoryUseCase useCase) =>
        {
            var input = new GetGamesByCategoryInput(id);
            try
            {
                var result = await useCase.ExecuteAsync(input);
                return Results.Ok(result);
            }
            catch (Exception ex)
            {
                return Results.BadRequest(new { Message = ex.Message });
            }
        }).WithTags("Games");
        var group = app.MapGroup("/api/games").WithTags("Games");
        group.MapPost("/", async (CreateGameInput input, CreateGameUseCase useCase) =>
        {
            var result = await useCase.ExecuteAsync(input);
            return Results.Created($"/api/games/{result.Id}", result);
        });

        group.MapGet("/", async (GetAllGamesUseCase useCase) =>
        {
            var result = await useCase.ExecuteAsync();
            return Results.Ok(result);
        });
        group.MapGet("/{id:guid}", async (Guid id, GetGameUseCase useCase) =>
        {
            var input = new GetGameInput(id);
            try
            {
                var result = await useCase.ExecuteAsync(input);
                return Results.Ok(result);
            }
            catch (Exception ex)
            {

                return Results.NotFound(new { Message = ex.Message });
            }
        });
        group.MapDelete("/{id:guid}", async (Guid id, DeleteGameUseCase useCase) =>
        {
            var input = new DeleteGameInput(id);
            try
            {
                var result = await useCase.ExecuteAsync(input);
                return Results.NoContent();
            }
            catch (Exception ex)
            {

                return Results.NotFound(new { Message = ex.Message });
            }
        });

        group.MapPatch("/{id:guid}", async (Guid id, UpdateGameRequest request, UpdateGameUseCase useCase) =>
        {

            var input = new UpdateGameInput(
                id,
                request.Title,
                request.Price,
                request.Rating,
                request.Downloads,
                request.CoverUrl,
                request.CategoryId
                );

            try
            {
                var result = await useCase.ExecuteAsync(input);

                return Results.Ok(result);
            }
            catch (Exception ex)
            {
                return Results.NotFound(new { Message = ex.Message });
            }
        });

        group.MapGet("/search", async ([AsParameters] SearchGameInput input, SearchGameUseCase useCase) =>
        {
            try
            {
                var result = await useCase.ExecuteAsync(input);
                return Results.Ok(result);
            }
            catch (Exception ex)
            {

                return Results.BadRequest(new { Message = ex.Message });
            }
        });
    }
}
