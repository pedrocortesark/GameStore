using GameStore.Api.Data;
using GameStore.Api.Models;
using GameStore.Api.Features.Games.Constants;

namespace GameStore.Api.Features.Games.CreateGame;

public static class CreateGameEndpoint
{
    public static void MapCreateGame(this IEndpointRouteBuilder app)
    {
        app.MapPost("/", (CreateGameDTO gameDto, GameStoreContext dbContext) =>
       {
        //    Genre? genre = dbContext.Genres.Find(gameDto.Genre);
        //    if (genre is null)
        //        return Results.BadRequest(new { Error = "Invalid genre ID", gameDto.Genre });

           var game = new Game
           {
               Id = Guid.NewGuid(),
               Name = gameDto.Name,
               Description = gameDto.Description,
               //Genre = genre,
               GenreId = gameDto.GenreId,
               Price = gameDto.Price,
               ReleaseDate = gameDto.ReleaseDate
           };

           dbContext.Games.Add(game);
           dbContext.SaveChanges();

           return Results.CreatedAtRoute(EndpointNames.GetGame,
                                           new { id = game.Id },
                                           new GameDetailsDTO(
                                               game.Id,
                                               game.Name,
                                               game.GenreId,
                                               game.Price,
                                               game.Description,
                                               game.ReleaseDate));
       })
       .WithParameterValidation();
    }
}
