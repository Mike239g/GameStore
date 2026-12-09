using GameStore.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Api.Data;

public static class DataExtensions
{
    public static void MigrateDb(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<GameStoreContext>();
        dbContext.Database.Migrate();
    }

    public static void AddGameStoreDb(this WebApplicationBuilder builder)
    {
        var connString = builder.Configuration.GetConnectionString("GameStore");

        // DbContext is scoped for the following reasons
        // 1. A new instance of DbContext is created per request
        // 2. DB connections are a limited and expensive resource
        // 3. DbContext is not thread-safe. That's why having a single instance wouldn't work
        // 4. Easier to manage transactions and ensure data consistency
        // 5. Reusing a single DbContext instance can lead to increased memory usage
        
        builder.Services.AddSqlite<GameStoreContext>(
            connString,
            optionsAction: options => options.UseSeeding((context, _) =>
            {
                if (!context.Set<Genre>().Any())
                {
                    context.Set<Genre>().AddRange(
                        new Genre { Name = "Fighting"},
                        new Genre { Name = "RPG"},
                        new Genre { Name = "Platformer"},
                        new Genre { Name = "Racing"},
                        new Genre { Name = "Sports"}
                    );
                    context.SaveChanges();
                }
            })
        );
    }
}