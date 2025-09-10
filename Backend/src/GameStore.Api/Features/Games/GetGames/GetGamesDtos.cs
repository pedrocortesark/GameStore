namespace GameStore.Api.Features.Games.GetGames;

public record GameSummaryDTO
(
    Guid Id,
    string Name,
    string Genre,
    decimal Price,
    DateOnly ReleaseDate
);
