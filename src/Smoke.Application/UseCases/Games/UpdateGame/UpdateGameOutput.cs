namespace Smoke.Application.UseCases.Games.UpdateGame;

public record UpdateGameOutput(
    Guid Id,
    string Title,
    int Price,
    int Rating,
    int Downloads,
    string CoverUrl,
    Guid? CategoryId
);
