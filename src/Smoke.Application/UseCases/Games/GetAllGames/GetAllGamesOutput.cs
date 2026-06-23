namespace Smoke.Application.UseCases.Games.GetAllGames;

public record GetAllGamesOutput(IEnumerable<GameItemOutput> Games);




public record GameItemOutput(
    Guid Id,
    string Title,
    string? CoverUrl,
    int? Price
);
