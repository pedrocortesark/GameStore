using GameStore.Api.Data;
using GameStore.Api.Models;

namespace GameStore.Api.Features.Games.UpdateGame;

public static class UpdateGameEndpoint
{
    public static void MapUpdateGame(this IEndpointRouteBuilder app)
    {
        app.MapPut("/{id}", (Guid id, UpdateGameDTO gameDTO, GameStoreContext dbContext) =>
        {
            // Genre? genre = data.GetGenreById(gameDTO.Genre);
            // if (genre is null)
            //     return Results.BadRequest(new { Error = "Invalid genre ID", gameDTO.Genre });

            Game? currentGame = dbContext.Games.Find(id);
            if (currentGame is null)
                return Results.NotFound();

            currentGame.Name = gameDTO.Name;
            // currentGame.Genre = genre;
            currentGame.GenreId = gameDTO.GenreId;
            currentGame.Price = gameDTO.Price;
            currentGame.ReleaseDate = gameDTO.ReleaseDate;
            currentGame.Description = gameDTO.Description;

            dbContext.SaveChanges();
            
            return Results.NoContent();
        })
        .WithParameterValidation();
    }
}
