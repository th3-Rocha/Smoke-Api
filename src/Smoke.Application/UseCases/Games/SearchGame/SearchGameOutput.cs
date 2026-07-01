using Smoke.Application.DTOs;
namespace Smoke.Application.UseCases.Games.SearchGame;

public record SearchGameOutput(IEnumerable<GameItemOutput> Games);
