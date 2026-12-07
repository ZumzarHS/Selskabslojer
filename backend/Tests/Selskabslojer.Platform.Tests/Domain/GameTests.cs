using System.Text.Json;
using Selskabslojer.Platform.Domain.Entities;
using Selskabslojer.Platform.Domain.Enums;

namespace Selskabslojer.Platform.Tests.Domain;

public class GameTests
{
    [Fact]
    public void UpdateConfigurationDoesNotChangeExistingSessionSnapshot()
    {
        using var originalConfiguration = JsonDocument.Parse("""{"questions":["A or B"]}""");
        using var updatedConfiguration = JsonDocument.Parse("""{"questions":["C or D"]}""");
        var game = CreateGame(originalConfiguration.RootElement);
        var session = CreateSession(game);

        game.UpdateConfiguration(updatedConfiguration.RootElement);

        Assert.Equal("{\"questions\":[\"A or B\"]}", session.ConfigurationSnapshot.GetRawText());
        Assert.Equal("{\"questions\":[\"C or D\"]}", game.Configuration.GetRawText());
    }

    [Fact]
    public void ConstructorRejectsNonObjectConfigurationAndNonUtcTimestamp()
    {
        using var arrayConfiguration = JsonDocument.Parse("[]");
        using var objectConfiguration = JsonDocument.Parse("{}");

        Assert.Throws<ArgumentException>(() => new Game(
            "Game",
            "Description",
            "template",
            arrayConfiguration.RootElement,
            GameVisibility.Public,
            Utc(1)));
        Assert.Throws<ArgumentException>(() => new Game(
            "Game",
            "Description",
            "template",
            objectConfiguration.RootElement,
            GameVisibility.Public,
            DateTime.SpecifyKind(Utc(1), DateTimeKind.Unspecified)));
    }

    internal static Game CreateGame(JsonElement? configuration = null)
    {
        using var defaultConfiguration = JsonDocument.Parse("""{"questions":[]}""");
        return new Game(
            "X or Y",
            "A party game",
            "xor-y",
            configuration ?? defaultConfiguration.RootElement,
            GameVisibility.Public,
            Utc(1));
    }

    internal static GameSession CreateSession(Game? game = null)
    {
        return new GameSession(
            game ?? CreateGame(),
            " ab12cd ",
            1,
            Utc(2),
            "Host",
            "host-token-hash");
    }

    internal static DateTime Utc(int day)
    {
        return new DateTime(2026, 1, day, 12, 0, 0, DateTimeKind.Utc);
    }
}