using System.ComponentModel.DataAnnotations;

namespace GameStore.Api.Features.Games.UpdateGame;

public record UpdateGameDTO
(
    [Required][StringLength(50)] string Name,
    Guid GenreId,
    [Range(1, 500)] decimal Price,
    [Required][StringLength(200)] string Description,
    DateOnly ReleaseDate
);
