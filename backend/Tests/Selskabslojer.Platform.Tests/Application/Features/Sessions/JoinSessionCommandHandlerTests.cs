
using System.Text.Json;
using Selskabslojer.Platform.Application.Abstractions.Persistence;
using Selskabslojer.Platform.Application.Abstractions.Security;
using Selskabslojer.Platform.Application.Common.Security;
using Selskabslojer.Platform.Application.Features.Sessions.JoinSession;
using Selskabslojer.Platform.Domain.Entities;
using Selskabslojer.Platform.Domain.Enums;
using Xunit;
using Selskabslojer.Platform.Tests.Fakes;


namespace Selskabslojer.Platform.Tests.Features.Sessions.JoinSession;

public sealed class JoinSessionCommandHandlerTests
{
    [Fact]
    public async Task Handle_WithValidCommand_AddsPlayerAndReturnsAccessToken()
    {
        // Arrange
        var (handler, session, repository) = CreateSut();

        var command = new JoinSessionCommand("ABC123", "Alice");

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(session.Id, result.Value.SessionId);
        Assert.Equal("raw-access-token", result.Value.AccessToken);

        var player = Assert.Single(
            session.Members.Where(m => m.Role == SessionMemberRole.Player));

        Assert.Equal(result.Value.MemberId, player.Id);
        Assert.Equal("Alice", player.DisplayName);
        Assert.Equal("hashed-access-token", player.TokenHash);

        Assert.Equal(1, repository.UpdateCallCount);
    }

    [Fact]
    public async Task Handle_WhenSessionDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        var (handler, _, repository) = CreateSut();
        repository.Session = null;

        var command = new JoinSessionCommand("UNKNOWN", "Alice");

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(JoinSessionErrors.SessionNotFound, result.Error);
        Assert.Equal(0, repository.UpdateCallCount);
    }

    [Fact]
    public async Task Handle_WhenSessionIsNotInLobby_ReturnsSessionNotJoinable()
    {
        // Arrange
        var (handler, session, repository) = CreateSut();

        session.Start(DateTime.UtcNow);

        var command = new JoinSessionCommand("ABC123", "Alice");

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(JoinSessionErrors.SessionNotJoinable, result.Error);
        Assert.Equal(0, repository.UpdateCallCount);
    }

    [Fact]
    public async Task Handle_WhenDisplayNameIsEmpty_ReturnsDisplayNameInvalid()
    {
        // Arrange
        var (handler, _, repository) = CreateSut();

        var command = new JoinSessionCommand("ABC123", "   ");

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(JoinSessionErrors.DisplayNameInvalid, result.Error);
        Assert.Equal(0, repository.UpdateCallCount);
    }

    [Fact]
    public async Task Handle_WhenDisplayNameIsTaken_ReturnsDisplayNameTaken()
    {
        // Arrange
        var (handler, _, repository) = CreateSut("Rasmus");

        var command = new JoinSessionCommand("ABC123", "rasmus");

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(JoinSessionErrors.DisplayNameTaken, result.Error);
        Assert.Equal(0, repository.UpdateCallCount);
    }

    [Fact]
    public async Task Handle_WithDisplayNameContainingWhitespace_TrimsDisplayName()
    {
        // Arrange
        var (handler, session, _) = CreateSut();

        var command = new JoinSessionCommand("ABC123", "  Alice  ");

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.True(result.IsSuccess);

        var player = Assert.Single(
            session.Members.Where(m => m.Role == SessionMemberRole.Player));

        Assert.Equal("Alice", player.DisplayName);
    }

    private static (
        JoinSessionCommandHandler Handler,
        GameSession Session,
        FakeGameSessionRepository Repository) CreateSut(
            string hostDisplayName = "Host")
    {
        var createdAt = DateTime.UtcNow.AddMinutes(-5);

        using var document = JsonDocument.Parse("{}");

        var game = new Game(
            Guid.NewGuid(),
            "Test game",
            "Test description",
            "xor-y",
            document.RootElement,
            GameVisibility.Public,
            createdAt);

        var session = new GameSession(
            game,
            "ABC123",
            1,
            createdAt,
            hostDisplayName,
            "host-token-hash");

        var repository = new FakeGameSessionRepository
        {
            Session = session
        };

        var tokenService = new FakeSessionAccessTokenService();

        var handler = new JoinSessionCommandHandler(
            repository,
            tokenService);

        return (handler, session, repository);
    }

    private sealed class FakeSessionAccessTokenService : ISessionAccessTokenService
    {
        public SessionAccessToken Generate()
        {
            return new SessionAccessToken(
                "raw-access-token",
                "hashed-access-token");
        }
    }
}
