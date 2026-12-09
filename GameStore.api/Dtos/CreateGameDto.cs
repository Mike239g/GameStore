using System.ComponentModel.DataAnnotations;
namespace GameStore.Api.Dtos;

// A DTO is a contract between the client and server since it represents
// a shared agreement about how data will be transfered and used
public record CreateGameDto(
    [Required][StringLength(50)] string Name,
    [Range(1, 50)] int GenreId,
    [Required][Range(1, 100)] float Price,
    [Required] DateOnly ReleaseDate
);