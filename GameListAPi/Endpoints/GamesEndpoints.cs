using GameListAPi.Data;
using GameListAPi.Dtos;
using GameListAPi.Entities;
using GameListAPi.Mapping;
using Microsoft.EntityFrameworkCore;

namespace GameListAPi.Endpoints;

public static class GamesEndpoints
{
    const string GetGameEndpointName = "GetGame";

    public static RouteGroupBuilder MapGamesEndpoint(this WebApplication app)
    {
        var group = app.MapGroup("/games")
                       .WithParameterValidation();

        // GET /games
        group.MapGet("/", async (GameStoreContext dbContext) =>
           await dbContext.Games
                     .Include(g => g.Genre)
                     .Select(g => g.ToGameSummaryDto())
                     .AsNoTracking()
                     .ToListAsync());


        // Get /games/{id}
        group.MapGet("/{id}", async (int Id, GameStoreContext dbContext) =>
        {
            Game? game = await dbContext.Games.FindAsync(Id);
            return game is null ? Results.NotFound() : Results.Ok(game.ToGameDetailsDto());
        })
        .WithName(GetGameEndpointName);


        // POST /games
        group.MapPost("/", async (CreateGameDto newGame, GameStoreContext dbContext) =>
        {
            Game game = newGame.ToEntity();

            dbContext.Games.Add(game);
            await dbContext.SaveChangesAsync();

            return Results.CreatedAtRoute
                (GetGameEndpointName, new { id = game.Id }, game.ToGameDetailsDto());
        });


        // PUT /games/{id}
        group.MapPut("/{id}", async (int id, UpdateGameDto updateGame, GameStoreContext dbContext) =>
        {
            var exisitingGame = await dbContext.Games.FindAsync(id);

            if (exisitingGame is null)
                return Results.NotFound();

            dbContext.Entry(exisitingGame)
                        .CurrentValues
                        .SetValues(updateGame.ToEntity(id));

            await dbContext.SaveChangesAsync();

            return Results.NoContent();
        });


        // DELETE /games/{id}
        group.MapDelete("/{id}", async (int id, GameStoreContext dbContext) =>
        {
            await dbContext.Games
                     .Where(g => g.Id == id)
                     .ExecuteDeleteAsync();

            return Results.NoContent();
        });

        return group;
    }
}