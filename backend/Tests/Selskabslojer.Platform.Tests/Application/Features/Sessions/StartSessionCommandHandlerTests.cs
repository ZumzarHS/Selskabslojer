
using System.Text.Json;
using Selskabslojer.Platform.Application.Abstractions.Security;
using Selskabslojer.Platform.Application.Common.Results;
using Selskabslojer.Platform.Application.Features.Sessions.StartSession;
using Selskabslojer.Platform.Domain.Entities;
using Selskabslojer.Platform.Domain.Enums;
using Selskabslojer.Platform.Tests.Fakes;

namespace Selskabslojer.Platform.Tests.Application.Features.Sessions;

public sealed class StartSessionCommandHandlerTests
{
    private const string HostAccessToken = "raw-access-token";

    [Fact]
    public async Task Handle_WhenSessionDoesNotExist_ReturnsSessionNotFound()
    {
        // Arrange
        var repository = new FakeGameSessionRepository();
        var handler = CreateHandler(repository, new FakeSessionAccessTokenService());

        var command = new StartSessionCommand("ABC123", HostAccessToken);

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(StartSessionErrors.SessionNotFound, result.Error);
        Assert.Equal(0, repository.UpdateCallCount);
    }

    [Fact]
    public async Task Handle_WhenSessionIsNotInLobby_ReturnsSessionAlreadyStarted()
    {
        // Arrange
        var session = CreateSession();
        session.Start(DateTime.UtcNow);

        var repository = new FakeGameSessionRepository(session: session);
        var gameModule = CreateGameModule();
        var handler = CreateHandler(
            repository,
            new FakeSessionAccessTokenService(),
            gameModule);

        var command = new StartSessionCommand("ABC123", HostAccessToken);

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(StartSessionErrors.SessionAlreadyStarted, result.Error);
        Assert.Equal(0, repository.UpdateCallCount);
        Assert.Equal(0, gameModule.InitializeCallCount);
    }

    [Fact]
    public async Task Handle_WhenGameModuleDoesNotExist_ReturnsGameModuleNotFound()
    {
        // Arrange
        var session = CreateSession();

        var repository = new FakeGameSessionRepository(session: session);
        var handler = CreateHandler(repository, new FakeSessionAccessTokenService());

        var command = new StartSessionCommand("ABC123", HostAccessToken);

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(StartSessionErrors.GameModuleNotFound, result.Error);
        Assert.Equal(0, repository.UpdateCallCount);
    }

    [Fact]
    public async Task Handle_WhenGameInitializationFails_ReturnsInitializationError()
    {
        // Arrange
        var session = CreateSession();

        var initializationError = new Error(
            "XorY.InvalidConfiguration",
            "The configuration is invalid.",
            ErrorType.Validation);

        var gameModule = new FakeGameModule(
            Result<JsonElement>.Failure(initializationError));

        var repository = new FakeGameSessionRepository(session: session);
        var handler = CreateHandler(
            repository,
            new FakeSessionAccessTokenService(),
            gameModule);

        var command = new StartSessionCommand("ABC123", HostAccessToken);

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(initializationError, result.Error);
        Assert.Equal(GameSessionStatus.Lobby, session.Status);
        Assert.Equal(0, repository.UpdateCallCount);
        Assert.Equal(1, gameModule.InitializeCallCount);
    }

    [Fact]
    public async Task Handle_WhenSessionCanBeStarted_InitializesAndUpdatesSession()
    {
        // Arrange
        var session = CreateSession();

        using var stateDocument = JsonDocument.Parse(
            """
            {
                "currentQuestionIndex": 0,
                "isRevealed": false,
                "answers": []
            }
            """);

        var initialState = stateDocument.RootElement.Clone();

        var gameModule = new FakeGameModule(
            Result<JsonElement>.Success(initialState));

        var repository = new FakeGameSessionRepository(session: session);
        var handler = CreateHandler(
            repository,
            new FakeSessionAccessTokenService(),
            gameModule);

        var command = new StartSessionCommand(" abc123 ", HostAccessToken);

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(GameSessionStatus.InProgress, session.Status);
        Assert.NotNull(session.StartedAtUtc);

        Assert.Equal(
            initialState.GetRawText(),
            session.State.GetRawText());

        Assert.Equal(1, repository.UpdateCallCount);
        Assert.Equal(1, gameModule.InitializeCallCount);

        Assert.Equal(
            session.ConfigurationSnapshot.GetRawText(),
            gameModule.ReceivedConfiguration.GetRawText());

        Assert.Single(gameModule.ReceivedPlayers);

        var member = Assert.Single(session.Members);
        var player = Assert.Single(gameModule.ReceivedPlayers);

        Assert.Equal(member.Id, player.MemberId);
        Assert.Equal(member.DisplayName, player.DisplayName);
        Assert.Equal(member.Role, player.Role);
    }

    [Fact]
    public async Task Handle_WhenAccessTokenIsInvalid_ReturnsMemberNotFound()
    {
        // Arrange
        var session = CreateSession();
        var repository = new FakeGameSessionRepository(session: session);
        var handler = CreateHandler(repository, new FakeSessionAccessTokenService());
        var command = new StartSessionCommand("ABC123", "invalid-access-token");

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(StartSessionErrors.MemberNotFound, result.Error);
        Assert.Equal(0, repository.UpdateCallCount);
    }

    [Fact]
    public async Task Handle_WhenMemberIsNotHost_ReturnsMemberNotHost()
    {
        // Arrange
        var session = CreateSession();
        session.AddPlayer("Player", "unexpected-token-hash", DateTime.UtcNow);

        var repository = new FakeGameSessionRepository(session: session);
        var handler = CreateHandler(repository, new FakeSessionAccessTokenService());
        var command = new StartSessionCommand("ABC123", "player-access-token");

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(StartSessionErrors.MemberNotHost, result.Error);
        Assert.Equal(0, repository.UpdateCallCount);
    }

    private static StartSessionCommandHandler CreateHandler(
        FakeGameSessionRepository repository,
        ISessionAccessTokenService accessTokenService,
        params FakeGameModule[] gameModules)
    {
        return new StartSessionCommandHandler(repository, gameModules, accessTokenService);
    }

    private static FakeGameModule CreateGameModule()
    {
        return new FakeGameModule(
            Result<JsonElement>.Success(
                JsonSerializer.SerializeToElement(new
                {
                    currentQuestionIndex = 0,
                    isRevealed = false,
                    answers = Array.Empty<object>()
                })));
    }

    private static GameSession CreateSession()
    {
        var createdAtUtc = DateTime.UtcNow;

        using var document = JsonDocument.Parse("{}");

        var game = new Game(
            Guid.NewGuid(),
            "Test Game",
            "Test Description",
            "xor-y",
            document.RootElement,
            GameVisibility.Public,
            createdAtUtc);

        return new GameSession(
            game,
            "ABC123",
            1,
            createdAtUtc,
            "Host",
            "hashed-access-token");
    }
}
