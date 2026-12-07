using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Selskabslojer.Platform.Contracts.Games;
using Selskabslojer.Platform.Domain.Entities;
using Selskabslojer.Platform.Domain.Enums;
using Selskabslojer.Platform.Infrastructure.Persistence;

namespace Selskabslojer.Platform.Infrastructure.Persistence.Seed;

public static class PlatformDataSeeder
{
    public static async Task SeedPlatformDataAsync(
        this IServiceProvider services,
        IReadOnlyCollection<GameSeedDefinition> gameDefinitions,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(gameDefinitions);

        await using var scope = services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var seedIds = new HashSet<Guid>();
        var hasChanges = false;

        foreach (var definition in gameDefinitions)
        {
            ArgumentNullException.ThrowIfNull(definition);

            if (!seedIds.Add(definition.Id))
            {
                throw new InvalidOperationException($"Duplicate game seed ID '{definition.Id}'.");
            }

            var existingGame = await dbContext.Games.FindAsync([definition.Id], cancellationToken);
            if (existingGame is not null)
            {
                if (!string.Equals(existingGame.TemplateKey, definition.TemplateKey, StringComparison.Ordinal))
                {
                    throw new InvalidOperationException(
                        $"Game seed ID '{definition.Id}' is already used by another game.");
                }

                if (!string.Equals(
                        existingGame.Configuration.GetRawText(),
                        definition.Configuration.GetRawText(),
                        StringComparison.Ordinal))
                {
                    existingGame.UpdateConfiguration(definition.Configuration);
                    hasChanges = true;
                }

                continue;
            }

            dbContext.Games.Add(new Game(
                definition.Id,
                definition.Title,
                definition.Description,
                definition.TemplateKey,
                definition.Configuration,
                GameVisibility.Public,
                DateTime.UtcNow));
            hasChanges = true;
        }

        if (hasChanges)
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
