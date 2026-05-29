using GameListAPi.Dtos;
using GameListAPi.Entities;
using Microsoft.EntityFrameworkCore;

namespace GameListAPi.Mapping;

public static class GameMapping
{
    public static Game ToEntity(this CreateGameDto newGame)
    {
        return new Game()
        {
            Name = newGame.Name,
            GenreId = newGame.GenreId,
            Price = newGame.Price,
            ReleaseDate = newGame.ReleaseDate
        };
    }
    public static Game ToEntity(this UpdateGameDto game, int Id)
    {
        return new Game()
        {
            Id = Id,
            Name = game.Name,
            GenreId = game.GenreId,
            Price = game.Price,
            ReleaseDate = game.ReleaseDate
        };
    }


    public static GameSummaryDto ToGameSummaryDto(this Game game)
    {
        return new 
            (
                game.Id,
                game.Name,
                game.Genre!.Name,
                game.Price,
                game.ReleaseDate
            );
    }
    public static GameDetailsDto ToGameDetailsDto(this Game game)
    {
        return new
            (
                game.Id,
                game.Name,
                game.GenreId,
                game.Price,
                game.ReleaseDate
            );
    }
 

}
