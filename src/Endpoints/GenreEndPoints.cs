namespace GameStoreApi.Endpoints;
using GameStoreApi.Data;
using GameStoreApi.Dtos;
using Microsoft.EntityFrameworkCore;

public static class GenreEndPoints
{
    public static void MapGenresEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/genres").WithTags("Genres");//WithTags is for Documentation (Grouping in Swagger)

        const string GetAllGenres = "GetAllGenres";

        group.MapGet("/", async (GameStoreContext dbContext) =>
        {
            var genres = await dbContext.Genres
                .Select(g => new GenreDto(g.Id, g.Name))
                .AsNoTracking()
                .ToListAsync();

            return Results.Ok(genres);
        })
        .WithName(GetAllGenres);
    }
}       