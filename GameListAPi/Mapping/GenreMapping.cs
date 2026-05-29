using GameListAPi.Dtos;
using GameListAPi.Entities;

namespace GameListAPi.Mapping;

public static class GenreMapping
{
    public static GenreDto ToDto(this Genre genre)
    {
        return new(genre.Id, genre.Name);
    }

}
