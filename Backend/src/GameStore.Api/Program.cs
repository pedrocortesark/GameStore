using GameStore.Api.Data;
using GameStore.Api.Features.Games;
using GameStore.Api.Features.Genres;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

/* What service lifetime to use for a DBContext?
- DbContext is designed to be used as a single Unit Of Work (UoW) instance.
- DbContext created --> entity changes tracked --> Save changes --> DbContext disposed.
- DB connections are expensive
- DbContext is not thread safe
- Increased memory usage due to change tracking

USE: Scoped service lifetime
- Aligning the context lifetime with the request lifetime is a common practice in web applications.
- There is only one thread executing each client request.
- Ensure each request has its own context instance.
*/
var connString = builder.Configuration.GetConnectionString("GameStoreSqliteDatabase");
builder.Services.AddSqlite<GameStoreContext>(connString);

var app = builder.Build();

app.MapGames();
app.MapGenres();

app.InitializeDb();

app.Run();