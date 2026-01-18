using System.ComponentModel.DataAnnotations;

namespace GameStoreApi.Dtos;

public record UpdateGameDto(
    string Name,
    [Required] int GenreId,
    decimal Price,
    DateOnly ReleaseDate
);