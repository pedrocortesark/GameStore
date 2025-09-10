namespace GameStore.Api.Features.Games.GetGame;

public record GameDetailsDTO
(
    Guid Id,
    string Name,
    Guid GenreId,
    decimal Price,
    string Description,
    DateOnly ReleaseDate
);
