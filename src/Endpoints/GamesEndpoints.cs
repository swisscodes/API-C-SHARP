using GameStoreApi.Data;
using GameStoreApi.Dtos;
using GameStoreApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GameStoreApi.Endpoints;

public static class GamesEndpoints
{
    //constants
    const string GetGameById = "GetGameById";

    public static void MapGamesEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/games");
        group.MapGet("/", async (GameStoreContext dbContext) =>
         await dbContext.Games.Include(game => game.Genre).Select(game => new GameSummaryDto(
                game.Id,
                game.Name,
                game.Genre!.Name,
                game.Price,
                game.ReleaseDate
            ))
            .AsNoTracking()
            .ToListAsync());

        group.MapGet("/{id}", async (int id, GameStoreContext dbContext) =>
        {
            var existingGame = await dbContext.Games.FindAsync(id);
            return existingGame is null ? Results.NotFound() : Results.Ok(
                new GameDetailsDto(
                    existingGame.Id,
                    existingGame.Name,
                    existingGame.GenreId,
                    existingGame.Price,
                    existingGame.ReleaseDate
                )
            );
        })
        .WithName(GetGameById);//WithName is for Code Logic (Generating links to this route).



        group.MapPost("/", async (CreateGameDto createGameDto, GameStoreContext dbContext) =>
        {
            Game newGame = new()
            {
                Name = createGameDto.Name,
                GenreId = createGameDto.GenreId,
                Price = createGameDto.Price,
                ReleaseDate = createGameDto.ReleaseDate
            };

            dbContext.Games.Add(newGame);
            await dbContext.SaveChangesAsync();

            GameDetailsDto newGameDto = new(
                newGame.Id,
                newGame.Name,
                newGame.GenreId,
                newGame.Price,
                newGame.ReleaseDate
            );
            return Results.CreatedAtRoute(GetGameById, new { id = newGameDto.Id }, newGameDto);
        });

        group.MapPut("/{id}", async (int id, UpdateGameDto updateGameDto, GameStoreContext dbContext) =>
        {
            var existingGame = await dbContext.Games.FindAsync(id);
            if (existingGame is null)
            {
                return Results.NotFound();
            }

            existingGame.Name = updateGameDto.Name;
            existingGame.GenreId = updateGameDto.GenreId;
            existingGame.Price = updateGameDto.Price;
            existingGame.ReleaseDate = updateGameDto.ReleaseDate;

            dbContext.Games.Update(existingGame);
            await dbContext.SaveChangesAsync();

            return Results.NoContent();
        });

        group.MapDelete("/{id}", async (int id, GameStoreContext dbContext) =>
        {
            var existingGame = await dbContext.Games.Where(g => g.Id == id).ExecuteDeleteAsync();

            if (existingGame == 0)
            {
                return Results.NotFound();
            }
            return Results.NoContent();
        });

    }
}
