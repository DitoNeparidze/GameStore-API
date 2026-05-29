using GameListAPi.Data;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;
using GameListAPi.Entities;
using GameListAPi.Mapping;
namespace GameListAPi.Endpoints;

public static class GenresEndpoints
{
    public static RouteGroupBuilder MapGenresEndpoint(this WebApplication app)
    {
        var group = app.MapGroup("/genres");

        group.MapGet("/", async (GameStoreContext dbContext) =>
            await dbContext.Genres.Select(g=> g.ToDto()).AsNoTracking().ToListAsync());

        group.MapGet("/{id}", async (int id, GameStoreContext dbContext) =>
            await dbContext.Genres.AsNoTracking().FirstOrDefaultAsync(g=> g.Id == id)
            is Genre genre
                ? Results.Ok(genre)
                : Results.NotFound());



        return group;

    }
}
