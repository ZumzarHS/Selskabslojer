
using Selskabslojer.Platform.Application.Common.Results;
using Selskabslojer.Platform.Application.Features.Sessions.GetSession;
using Selskabslojer.Platform.Domain.Entities;
using Selskabslojer.Platform.Domain.Enums;
using Selskabslojer.Platform.Tests.Fakes;

namespace Selskabslojer.Platform.Tests.Application.Features.Sessions;

public class GetSessionQueryHandlerTests
{
    [Fact]
    public async Task Handle_WhenSessionExists_ReturnsSessionWithMembers()
    {
        // Arrange
        var session = CreateSession();
        var repository = new FakeGameSessionRepository(session: session);
        var handler = new GetSessionQueryHandler(repository);

        var query = new GetSessionQuery("ABC123");

        // Act
        var result = await handler.Handle(query);

        // Assert
        Assert.True(result.IsSuccess);

        Assert.Equal(session.Id, result.Value.SessionId);
        Assert.Equal(session.SessionCode, result.Value.SessionCode);
        Assert.Equal(session.GameId, result.Value.GameId);
        Assert.Equal(GameSessionStatus.Lobby, result.Value.Status);
        Assert.Equal(session.TemplateKey, result.Value.TemplateKey);

        Assert.Equal(2, result.Value.Members.Count);

        var host = Assert.Single(result.Value.Members, m => m.Role == SessionMemberRole.Host);

        Assert.Equal("Host", host.DisplayName);

        var player = Assert.Single(result.Value.Members, m => m.Role == SessionMemberRole.Player);

        Assert.Equal("Player", player.DisplayName);
    }

    [Fact]
    public async Task Handle_WhenSessionDoesNotExist_ReturnsSessionNotFound()
    {
        // Arrange
        var repository = new FakeGameSessionRepository();
        var handler = new GetSessionQueryHandler(repository);

        var query = new GetSessionQuery("ABC123");

        // Act
        var result = await handler.Handle(query);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(
            GetSessionErrors.SessionNotFound,
            result.Error);
    }

    [Theory]
    [InlineData("abc123")]
    [InlineData(" ABC123 ")]
    [InlineData(" abc123 ")]
    public async Task Handle_NormalizesSessionCodeBeforeLookup(string sessionCode)
    {
        // Arrange
        var session = CreateSession();
        var repository = new FakeGameSessionRepository(session: session);
        var handler = new GetSessionQueryHandler(repository);

        var query = new GetSessionQuery(sessionCode);

        // Act
        var result = await handler.Handle(query);

        // Assert
        Assert.True(result.IsSuccess);
    }

    private static GameSession CreateSession()
    {
        var createdAt = DateTime.UtcNow.AddMinutes(-5);

        var game = new Game(
            Guid.NewGuid(),
            "X or Y",
            "A party game",
            "xor-y",
            System.Text.Json.JsonDocument.Parse("{}").RootElement,
            GameVisibility.Public,
            createdAt);

        var session = new GameSession(
            game,
            "ABC123",
            1,
            createdAt,
            "Host",
            "host-token-hash");

        session.AddPlayer(
            "Player",
            "player-token-hash",
            DateTime.UtcNow);

        return session;
    }
}
