
using Selskabslojer.Platform.Application.Abstractions.Games;
using Selskabslojer.Platform.Application.Common.Results;
using Selskabslojer.Platform.Application.Features.Sessions.ExecuteGameAction;
using Selskabslojer.Platform.Domain.Entities;
using Selskabslojer.Platform.Domain.Enums;
using Selskabslojer.Platform.Tests.Fakes;
using System.Text.Json;

namespace Selskabslojer.Platform.Tests.Application.Features.Sessions;

public sealed class ExecuteGameActionCommandHandlerTests
{
    [Fact]
    public async Task Handle_WithValidCommand_ExecutesActionAndReturnsGameView()
    {
        // Arrange
        var (handler, session, gameModule, accessToken, repository) =
            CreateSut();

        var payload = JsonSerializer.SerializeToElement(
            new { answer = "X" });

        var command = new ExecuteGameActionCommand(
            "ABC123",
            accessToken,
            "SubmitAnswer",
            payload);

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.True(result.IsSuccess);

        Assert.Equal(
            "Test game view",
            result.Value.GameView.GetProperty("message").GetString());

        Assert.Equal(
            GameSessionStatus.InProgress,
            result.Value.SessionStatus);

        Assert.Equal(1, gameModule.ExecuteGameActionCallCount);
        Assert.Equal(1, gameModule.GetGameViewCallCount);
        Assert.Equal(1, repository.UpdateCallCount);

        Assert.Equal("SubmitAnswer", gameModule.ReceivedAction);
        Assert.Equal(
            "X",
            gameModule.ReceivedPayload.GetProperty("answer").GetString());

        Assert.Equal(
            "updated",
            session.State.GetProperty("value").GetString());

        // GetGameView must receive the updated state.
        Assert.Equal(
            "updated",
            gameModule.ReceivedState.GetProperty("value").GetString());

        var host = Assert.Single(session.Members);

        Assert.Equal(host.Id, gameModule.ReceivedPlayer!.MemberId);
        Assert.Equal(SessionMemberRole.Host, gameModule.ReceivedPlayer.Role);
        Assert.Single(gameModule.ReceivedPlayers);
    }

    [Fact]
    public async Task Handle_WhenSessionDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        var (handler, _, gameModule, accessToken, repository) = CreateSut();

        repository.Session = null;

        var command = new ExecuteGameActionCommand(
            "UNKNOWN",
            accessToken,
            "SubmitAnswer",
            JsonSerializer.SerializeToElement(new { answer = "X" }));

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ExecuteGameActionErrors.SessionNotFound, result.Error);

        Assert.Equal(0, gameModule.ExecuteGameActionCallCount);
    }

    [Fact]
    public async Task Handle_WhenAccessTokenIsInvalid_ReturnsForbidden()
    {
        // Arrange
        var (handler, _, gameModule, _, _) = CreateSut();

        var command = new ExecuteGameActionCommand(
            "ABC123",
            "invalid-access-token",
            "SubmitAnswer",
            JsonSerializer.SerializeToElement(new { answer = "X" }));

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ExecuteGameActionErrors.MemberNotFound, result.Error);

        Assert.Equal(0, gameModule.ExecuteGameActionCallCount);
    }

    [Fact]
    public async Task Handle_WhenSessionIsNotInProgress_ReturnsFailure()
    {
        // Arrange
        var (handler, _, gameModule, accessToken, _) =
            CreateSut(startSession: false);

        var command = new ExecuteGameActionCommand(
            "ABC123",
            accessToken,
            "SubmitAnswer",
            JsonSerializer.SerializeToElement(new { answer = "X" }));

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(
            ExecuteGameActionErrors.SessionNotInProgress,
            result.Error);

        Assert.Equal(0, gameModule.ExecuteGameActionCallCount);
    }

    [Fact]
    public async Task Handle_WhenGameModuleDoesNotExist_ReturnsFailure()
    {
        // Arrange
        var (handler, _, _, accessToken, _) =
            CreateSut(registerGameModule: false);

        var command = new ExecuteGameActionCommand(
            "ABC123",
            accessToken,
            "SubmitAnswer",
            JsonSerializer.SerializeToElement(new { answer = "X" }));

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(
            ExecuteGameActionErrors.GameModuleNotFound,
            result.Error);
    }

    [Fact]
    public async Task Handle_WhenGameActionFails_ReturnsFailureWithoutSavingState()
    {
        // Arrange
        var actionError = new Error(
            "Test.ActionFailed",
            "The game action failed.",
            ErrorType.Failure);

        var (handler, _, gameModule, accessToken, repository) =
            CreateSut(
                actionResult: Result<GameActionResult>.Failure(actionError));

        var command = new ExecuteGameActionCommand(
            "ABC123",
            accessToken,
            "SubmitAnswer",
            JsonSerializer.SerializeToElement(new { answer = "X" }));

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(actionError, result.Error);

        Assert.Equal(1, gameModule.ExecuteGameActionCallCount);
        Assert.Equal(0, gameModule.GetGameViewCallCount);
        Assert.Equal(0, repository.UpdateCallCount);
    }

    [Fact]
    public async Task Handle_WhenGameViewFails_ReturnsFailureAfterSavingState()
    {
        // Arrange
        var viewError = new Error(
            "Test.GameViewFailed",
            "The game view could not be generated.",
            ErrorType.Failure);

        var (handler, session, gameModule, accessToken, repository) =
            CreateSut(
                gameViewResult: Result<JsonElement>.Failure(viewError));

        var command = new ExecuteGameActionCommand(
            "ABC123",
            accessToken,
            "SubmitAnswer",
            JsonSerializer.SerializeToElement(new { answer = "X" }));

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(viewError, result.Error);

        Assert.Equal(1, repository.UpdateCallCount);
        Assert.Equal(1, gameModule.ExecuteGameActionCallCount);
        Assert.Equal(1, gameModule.GetGameViewCallCount);

        Assert.Equal(
            "updated",
            session.State.GetProperty("value").GetString());
    }

    [Fact]
    public async Task Handle_WhenGameActionDoesNotCompleteGame_LeavesSessionInProgress()
    {
        // Arrange
        var (handler, session, _, accessToken, _) = CreateSut(
            actionResult: Result<GameActionResult>.Success(
                new GameActionResult(
                    State: JsonSerializer.SerializeToElement(new { value = "updated" }),
                    IsCompleted: false)));

        var command = new ExecuteGameActionCommand(
            "ABC123",
            accessToken,
            "SubmitAnswer",
            JsonSerializer.SerializeToElement(new { answer = "X" }));

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(GameSessionStatus.InProgress, session.Status);
        Assert.Null(session.EndedAtUtc);
        Assert.Equal(GameSessionStatus.InProgress, result.Value.SessionStatus);
    }

    [Fact]
    public async Task Handle_WhenGameActionCompletesGame_CompletesSession()
    {
        // Arrange
        var (handler, session, _, accessToken, repository) = CreateSut(
            actionResult: Result<GameActionResult>.Success(
                new GameActionResult(
                    State: JsonSerializer.SerializeToElement(new { value = "updated" }),
                    IsCompleted: true)));

        var command = new ExecuteGameActionCommand(
            "ABC123",
            accessToken,
            "NextQuestion",
            JsonSerializer.SerializeToElement(new { }));

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(GameSessionStatus.Completed, session.Status);
        Assert.Equal(GameSessionStatus.Completed, result.Value.SessionStatus);
        Assert.NotNull(session.EndedAtUtc);
        Assert.Equal(1, repository.UpdateCallCount);
    }

    private static (
        ExecuteGameActionCommandHandler Handler,
        GameSession Session,
        FakeGameModule GameModule,
        string AccessToken,
        FakeGameSessionRepository Repository) CreateSut(
            bool startSession = true,
            bool registerGameModule = true,
            Result<GameActionResult>? actionResult = null,
            Result<JsonElement>? gameViewResult = null)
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
                JsonSerializer.SerializeToElement(
                    new { value = "initial" }));
        }

        var repository = new FakeGameSessionRepository
        {
            Session = session
        };

        var updatedState = JsonSerializer.SerializeToElement(
            new { value = "updated" });

        var gameView = JsonSerializer.SerializeToElement(
            new { message = "Test game view" });

        var gameModule = new FakeGameModule(
            Result<JsonElement>.Success(updatedState),
            gameViewResult ?? Result<JsonElement>.Success(gameView),
            actionResult ?? Result<GameActionResult>.Success(
                new GameActionResult(
                    State: updatedState,
                    IsCompleted: false)));

        var gameModules = registerGameModule
            ? new IGameModule[] { gameModule }
            : [];

        var handler = new ExecuteGameActionCommandHandler(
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
