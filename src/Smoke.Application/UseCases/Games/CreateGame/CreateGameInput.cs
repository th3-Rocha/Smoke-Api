namespace Somoke.Application.UseCases.Games.CreateGame;

public record CreateGameInput(string Title, int? Price = null, int? Rating = null, int? Downloads = null, string? CoverUrl = null);
