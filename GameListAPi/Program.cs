using GameListAPi.Data;
using GameListAPi.Endpoints;

var builder = WebApplication.CreateBuilder(args);

var connString = builder.Configuration.GetConnectionString("GameStore");
builder.Services.AddSqlite<GameStoreContext>(connString);


var app = builder.Build();

app.MapGamesEndpoint();
app.MapGenresEndpoint();

//app.MapGet("/", () => "Hello My G");

await app.MigrateDbAsync();

app.Run();

