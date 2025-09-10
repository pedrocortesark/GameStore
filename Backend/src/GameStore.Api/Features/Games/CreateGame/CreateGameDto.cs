using System.ComponentModel.DataAnnotations;

namespace GameStore.Api.Features.Games.CreateGame;

public record CreateGameDTO
(
    [Required][StringLength(50)] string Name,
    Guid GenreId,
    [Range(1, 500)] decimal Price,
    [Required][StringLength(200)] string Description,
    DateOnly ReleaseDate
);

public record GameDetailsDTO
(
    Guid Id,
    string Name,
    Guid GenreId,
    decimal Price,
    string Description,
    DateOnly ReleaseDate
);
