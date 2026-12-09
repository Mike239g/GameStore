namespace GameStore.Api.Dtos;

// A DTO is a contract between the client and server since it represents
// a shared agreement about how data will be transfered and used
public record GameDetailsDto(
    int Id,
    string Name,
    int GenreId,
    float Price,
    DateOnly ReleaseDate
);