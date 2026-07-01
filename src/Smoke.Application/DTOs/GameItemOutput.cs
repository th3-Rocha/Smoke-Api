namespace Smoke.Application.DTOs;

public record GameItemOutput(
    Guid Id,
    string Title,
    string? CoverUrl,
    int? Price
);
