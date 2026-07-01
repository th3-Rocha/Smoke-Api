namespace Smoke.Application.UseCases.Games.CreateGame;

public record CreateGameInput(
    string Title,
    Guid? CategoryId = null,
    string? CoverUrl = null,
    int? Price = null,
    int? Rating = null,
    int? Downloads = null
);
