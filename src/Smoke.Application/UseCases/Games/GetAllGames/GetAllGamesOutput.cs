using Smoke.Application.DTOs;
namespace Smoke.Application.UseCases.Games.GetAllGames;

public record GetAllGamesOutput(IEnumerable<GameItemOutput> Games);
