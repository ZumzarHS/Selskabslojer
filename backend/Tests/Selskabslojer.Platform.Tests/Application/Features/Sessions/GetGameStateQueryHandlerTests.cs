using Selskabslojer.Platform.Application.Abstractions.Games;
using Selskabslojer.Platform.Application.Common.Results;
using Selskabslojer.Platform.Application.Features.Sessions.GetGameState;
using Selskabslojer.Platform.Domain.Entities;
using Selskabslojer.Platform.Domain.Enums;
using Selskabslojer.Platform.Tests.Fakes;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Selskabslojer.Platform.Tests.Application.Features.Sessions;

public sealed class GetGameStateQueryHandlerTests
{
    [Fact]
    public async Task Handle_WithValidQuery_ReturnsGameView()
    {
        // Arrange
        var (handler, session, gameModule, accessToken, _) = CreateSut();

        var query = new GetGameStateQuery("ABC123", accessToken);

        // Act
        var result = await handler.Handle(query);

        // Assert
        Assert.True(result.IsSuccess);

        Assert.Equal(GameSessionStatus.InProgress, result.Value.SessionStatus);
        Assert.Equal(
            "Test game view",
            result.Value.GameView.GetProperty("message").GetString());

        var receivedPlayer = Assert.IsType<GamePlayer>(
            gameModule.ReceivedPlayer);

        var host = Assert.Single(session.Members);

        Assert.Equal(host.Id, receivedPlayer.MemberId);
        Assert.Equal("Host", receivedPlayer.DisplayName);
        Assert.Equal(SessionMemberRole.Host, receivedPlayer.Role);

        Assert.Single(gameModule.ReceivedPlayers);
    }

    [Fact]
    public async Task Handle_WhenSessionIsCompleted_ReturnsGameView()
    {
        // Arrange
        var (handler, session, gameModule, accessToken, _) = CreateSut();

        session.Complete(DateTime.UtcNow);

        var query = new GetGameStateQuery("ABC123", accessToken);

        // Act
        var result = await handler.Handle(query);

        // Assert
        Assert.True(result.IsSuccess);

        Assert.Equal(GameSessionStatus.Completed, result.Value.SessionStatus);
        Assert.Equal(
            "Test game view",
            result.Value.GameView.GetProperty("message").GetString());

        var response = JsonSerializer.SerializeToElement(
            result.Value,
            new JsonSerializerOptions(JsonSerializerDefaults.Web)
            {
                Converters = { new JsonStringEnumConverter() }
            });

        Assert.Equal("Completed", response.GetProperty("sessionStatus").GetString());
        Assert.Equal(
            "Test game view",
            response.GetProperty("gameView").GetProperty("message").GetString());
        Assert.Equal(1, gameModule.GetGameViewCallCount);
    }

    [Fact]
    public async Task Handle_WhenSessionDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        var (handler, _, _, accessToken, repository) = CreateSut();

        repository.Session = null;

        var query = new GetGameStateQuery("UNKNOWN", accessToken);

        // Act
        var result = await handler.Handle(query);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(GetGameStateErrors.SessionNotFound, result.Error);
    }

    [Fact]
    public async Task Handle_WhenAccessTokenIsInvalid_ReturnsForbidden()
    {
        // Arrange
        var (handler, _, gameModule, _, _) = CreateSut();

        var query = new GetGameStateQuery(
            "ABC123",
            "invalid-access-token");

        // Act
        var result = await handler.Handle(query);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(GetGameStateErrors.MemberNotFound, result.Error);

        Assert.Null(gameModule.ReceivedPlayer);
    }

    [Fact]
    public async Task Handle_WhenSessionIsNotInProgress_ReturnsFailure()
    {
        // Arrange
        var (handler, _, gameModule, accessToken, _) = CreateSut(
            startSession: false);

        var query = new GetGameStateQuery("ABC123", accessToken);

        // Act
        var result = await handler.Handle(query);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(GetGameStateErrors.SessionNotInProgress, result.Error);

        Assert.Null(gameModule.ReceivedPlayer);
    }

    [Fact]
    public async Task Handle_WhenGameModuleDoesNotExist_ReturnsFailure()
    {
        // Arrange
        var(handler, _, _, accessToken, _) = CreateSut(
            registerGameModule: false);

        var query = new GetGameStateQuery("ABC123", accessToken);

        // Act
        var result = await handler.Handle(query);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(GetGameStateErrors.GameModuleNotFound, result.Error);
    }

    private static (
        GetGameStateQueryHandler Handler,
        GameSession Session,
        FakeGameModule GameModule,
        string AccessToken,
        FakeGameSessionRepository Repository) CreateSut(
            bool startSession = true,
            bool registerGameModule = true)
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

        var tokenService = new FakeSessionAccessTokenService();
        var generatedToken = tokenService.Generate();

        var session = new GameSession(
            game,
            "ABC123",
            1,
            createdAt,
            "Host",
            generatedToken.TokenHash);

        if (startSession)
        {
            session.Start(DateTime.UtcNow);

            session.UpdateState(
                JsonSerializer.SerializeToElement(new { }));
        }

        var repository = new FakeGameSessionRepository
        {
            Session = session
        };

        var gameView = JsonSerializer.SerializeToElement(
            new { message = "Test game view" });

        var gameModule = new FakeGameModule(
            Result<JsonElement>.Success(JsonSerializer.SerializeToElement(new { })),
            Result<JsonElement>.Success(gameView));

        var gameModules = registerGameModule
            ? new IGameModule[] { gameModule }
            : [];

        var handler = new GetGameStateQueryHandler(
            repository,
            gameModules,
            tokenService);

        return (
            handler,
            session,
            gameModule,
            generatedToken.Token,
            repository);
    }
}