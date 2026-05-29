using System.ComponentModel.DataAnnotations;

namespace GameListAPi.Dtos;

public record UpdateGameDto(
    [Required][StringLength(50)] string Name,
    int GenreId,
    [Range(1, 100)] decimal Price,
    [Range(typeof(DateOnly), "1970-1-1", "2030-1-1")] DateOnly ReleaseDate);
