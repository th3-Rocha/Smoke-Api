using Smoke.Application.DTOs;
namespace Smoke.Application.UseCases.Games.GetGamesByCategory;

public record GetGamesByCategoryOutput(IEnumerable<GameItemOutput> Games);
