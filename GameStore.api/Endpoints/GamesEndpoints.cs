namespace GameStore.Api.Endpoints;

using GameStore.Api.Data;
using GameStore.Api.Dtos;
using GameStore.Api.Models;
using Microsoft.VisualBasic;

public static class GameEndpoints
{
    const string GetGameEndpointName = "GetGame";
    private static readonly List<GameDto> games = [
    new (
        1, 
        "Street Fighter II", 
        "Fighting", 
        19.99f,
        new DateOnly(1992, 7, 15)),
    new (
        2, 
        "Final Fantasy VII Rebirth", 
        "RPG", 
        69.99f,
        new DateOnly(2024, 2, 29)),
    new (
        3, 
        "Astro Bot", 
        "Platformer", 
        59.99f,
        new DateOnly(2024, 9, 6))
    ];

    public static void MapGamesEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/games");
        
        // GET /games
        group.MapGet("/", () => games);


        // Get a specific game
        group.MapGet("/{id}", (int id) => 
        {
            var game = games.Find(game => game.Id == id);
            
            return game is null ? Results.NotFound() : Results.Ok(game);
        })
        .WithName(GetGameEndpointName);

        // Post /games
        group.MapPost("/", (CreateGameDto newGame, GameStoreContext dbContext) =>
        {

            Game game = new()
            {
                Name = newGame.Name,
                GenreId = newGame.GenreId,
                Price = newGame.Price,
                ReleaseDate = newGame.ReleaseDate
            };

            dbContext.Games.Add(game);
            dbContext.SaveChanges();

            GameDetailsDto gameDto = new(
                game.Id,
                game.Name,
                game.GenreId,
                game.Price,
                game.ReleaseDate
            );

            return Results.CreatedAtRoute(GetGameEndpointName, new {id = gameDto.Id}, gameDto);
        });

        // PUT /games/{id}
        group.MapPut("/{id}",(int id, UpdateGameDto updatedGame) =>
        {
            var index = games.FindIndex(game => game.Id == id);
            
            if (index == -1)
            {
                return Results.NotFound();
            }

            games[index] = new GameDto(
                id,
                updatedGame.Name,
                updatedGame.Genre,
                updatedGame.Price,
                updatedGame.ReleaseDate
            );

            return Results.NoContent();
        });

        // DELETE /games/{id}

        group.MapDelete("/{id}", (int id) =>
        {
            games.RemoveAll(games => games.Id == id);

            return Results.NoContent();
        });

        // DELETE all games
        group.MapDelete("/", () => 
        {
            games.Clear();
            return Results.NoContent();
        });


    }
}