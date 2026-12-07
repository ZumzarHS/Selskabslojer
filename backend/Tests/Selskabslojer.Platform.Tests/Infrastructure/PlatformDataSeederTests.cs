using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Selskabslojer.Platform.Contracts.Games;
using Selskabslojer.Platform.Domain.Entities;
using Selskabslojer.Platform.Domain.Enums;
using Selskabslojer.Platform.Infrastructure.Persistence;
using Selskabslojer.Platform.Infrastructure.Persistence.Seed;

namespace Selskabslojer.Platform.Tests.Infrastructure;

public class PlatformDataSeederTests
{
    [Fact]
    public async Task SeedPlatformDataCanRunRepeatedlyWithoutCreatingDuplicates()
    {
        using var initialConfiguration = JsonDocument.Parse("""{"optionX":"Old X","optionY":"Old Y","questions":[]}""");
        using var refreshedConfiguration = JsonDocument.Parse("""{"optionX":"Laks","optionY":"Hval","questions":[{"text":"Hvilken af de to er et pattedyr?","correctAnswer":"Y"}]}""");
        var definition = new GameSeedDefinition(
            Guid.Parse("d6536321-745a-4f20-a2a8-ec931f36b2e3"),
            "X or Y",
            "A party game",
            "xor-y",
            initialConfiguration.RootElement);
        var databaseName = Guid.NewGuid().ToString();
        var services = new ServiceCollection();
        services.AddDbContext<AppDbContext>(options =>
            options.UseInMemoryDatabase(databaseName));
        await using var provider = services.BuildServiceProvider();

        await provider.SeedPlatformDataAsync([definition]);
        await provider.SeedPlatformDataAsync([definition with { Configuration = refreshedConfiguration.RootElement }]);

        await using var scope = provider.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var game = await dbContext.Games.SingleAsync();

        Assert.Equal(definition.Id, game.Id);
        Assert.Equal(definition.TemplateKey, game.TemplateKey);
        Assert.Equal(GameVisibility.Public, game.Visibility);
        Assert.Equal(
            "{\"optionX\":\"Laks\",\"optionY\":\"Hval\",\"questions\":[{\"text\":\"Hvilken af de to er et pattedyr?\",\"correctAnswer\":\"Y\"}]}",
            game.Configuration.GetRawText());
    }

    [Fact]
    public async Task SeedPlatformDataRejectsDuplicateIdsInOneBatch()
    {
        using var configuration = JsonDocument.Parse("""{"questions":[]}""");
        var definition = new GameSeedDefinition(
            Guid.Parse("d6536321-745a-4f20-a2a8-ec931f36b2e3"),
            "X or Y",
            "A party game",
            "xor-y",
            configuration.RootElement);
        var services = new ServiceCollection();
        services.AddDbContext<AppDbContext>(options =>
            options.UseInMemoryDatabase(Guid.NewGuid().ToString()));
        await using var provider = services.BuildServiceProvider();

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            provider.SeedPlatformDataAsync([definition, definition]));
    }
}
