using Aether.Crm.Infrastructure.Data.DataBaseContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Aether.Crm.Infrastructure.Extensions;

public static class DatabaseExtensions
{
    public static async Task InitialDatabaseAsync(
        this IServiceProvider provider)
    {
        using var scope = provider.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        await dbContext.Database.MigrateAsync();
        await SeedData(dbContext);
    }

    private static async Task SeedData(ApplicationDbContext dbContext)
    {
        await SeedComponentDefinition(dbContext);
    }

    private static async Task SeedComponentDefinition(ApplicationDbContext dbContext)
    {
        if (!await dbContext.ComponentDefinitions.AnyAsync())
        {
            await dbContext.ComponentDefinitions.AddRangeAsync(Initial.ComponentDefinitions);
            await dbContext.SaveChangesAsync();
        }
    }
}
