
using Selskabslojer.Platform.Application.Features.Games.GetGames;
using Selskabslojer.Platform.Domain.Entities;
using Selskabslojer.Platform.Domain.Enums;
using Selskabslojer.Platform.Tests.Fakes;

namespace Selskabslojer.Platform.Tests.Application.Features.Games;

public sealed class GetGamesQueryHandlerTests
{
    [Fact]
    public async Task Handle_WhenPublicGamesExist_ReturnsPublicGames()
    {
        // Arrange
        var publicGame = CreateGame("Public game", GameVisibility.Public);
        var privateGame = CreateGame("Private game", GameVisibility.Private);

        var repository = new FakeGameRepository(
            [publicGame, privateGame]);

        var handler = new GetGamesQueryHandler(repository);
        var query = new GetGamesQuery();

        // Act
        var result = await handler.Handle(query);

        // Assert
        var game = Assert.Single(result);
        Assert.Equal(publicGame.Id, game.Id);
    }

    [Fact]
    public async Task Handle_WhenNoPublicGamesExist_ReturnsEmptyCollection()
    {
        // Arrange
        var privateGame = CreateGame("Private game", GameVisibility.Private);

        var repository = new FakeGameRepository([privateGame]);
        var handler = new GetGamesQueryHandler(repository);
        var query = new GetGamesQuery();

        // Act
        var result = await handler.Handle(query);

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task Handle_WhenNoGamesExist_ReturnsEmptyCollection()
    {
        // Arrange
        var repository = new FakeGameRepository();
        var handler = new GetGamesQueryHandler(repository);
        var query = new GetGamesQuery();

        // Act
        var result = await handler.Handle(query);

        // Assert
        Assert.Empty(result);
    }

    private static Game CreateGame(string title, GameVisibility visibility)
    {
        using var document = System.Text.Json.JsonDocument.Parse("{}");

        return new Game(
            Guid.NewGuid(),
            title,
            "Test description",
            "xor-y",
            document.RootElement,
            visibility,
            DateTime.UtcNow);
    }
}
