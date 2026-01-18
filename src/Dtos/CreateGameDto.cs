using System.ComponentModel.DataAnnotations;

namespace GameStoreApi.Dtos;

public record CreateGameDto(
    [Required, StringLength(50)] string Name,
    [Required] int GenreId,
    decimal Price,
    DateOnly ReleaseDate
);