namespace Smoke.Application.UseCases.Games.GetGame;

public record GetGameOutput(Guid Id, string Title, int Price, int Rating, int Downloads, string CoverUrl);
