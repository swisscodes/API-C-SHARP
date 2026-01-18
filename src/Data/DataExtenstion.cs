using Microsoft.EntityFrameworkCore;
using GameStoreApi.Models;

namespace GameStoreApi.Data;

public static class DataExtensions
{
    public static void MigrateDb(this WebApplication app)
    {
        using var db = app.Services.CreateScope()
            .ServiceProvider
            .GetRequiredService<GameStoreContext>();

        db.Database.Migrate();

    }

    public static void AddGameStoreDb(this WebApplicationBuilder builder )
    {
        var connString = builder.Configuration.GetConnectionString("GameStoreDb");
        builder.Services.AddSqlite<GameStoreContext>(connString, 
            optionsAction: options => options.UseSeeding((context, _) =>
            {
                if (!context.Set<Genre>().Any())
                {
                    context.Set<Genre>().AddRange(
                        new Genre {Name = "Action-Adventure" },
                        new Genre { Name = "Action" },
                        new Genre {Name = "RPG" },
                        new Genre {Name = "Simulation" }
                    );
                }
                context.SaveChanges();
            })
        );
    }
}