namespace Smoke.Application.UseCases.Games.SearchGame;

public record SearchGameInput(decimal? minPrice, decimal? maxPrice, string? sortBy, int take, int page = 1);
