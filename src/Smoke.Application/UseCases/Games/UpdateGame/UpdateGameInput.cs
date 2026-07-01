namespace Smoke.Application.UseCases.Games.UpdateGame;

public record UpdateGameInput(
    Guid Id,
    string? Title,
    int? Price,
    int? Rating,
    int? Downloads,
    string? CoverUrl,
    Guid? CateogryId
);
