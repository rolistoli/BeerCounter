using BeerCounter.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BeerCounter.Api.Extensions;

public static class DatabaseExtensions
{
    public static async Task EnsureDatabaseCreatedAsync(this WebApplication app)
    {
        if (!app.Configuration.GetValue("Database:EnsureCreated", false))
        {
            return;
        }

        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await dbContext.Database.EnsureCreatedAsync();
    }
}
