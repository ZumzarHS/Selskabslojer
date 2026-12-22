using System.Text.Json;
using Selskabslojer.Platform.Application.Abstractions.Games;
using Selskabslojer.Platform.Application.Abstractions.Persistence;
using Selskabslojer.Platform.Application.Abstractions.Sessions;
using Selskabslojer.Platform.Application.Features.Sessions.CreateSession;
using Selskabslojer.Platform.Contracts.Games;
using Selskabslojer.Platform.Domain.Entities;
using Selskabslojer.Platform.Domain.Enums;
using Selskabslojer.Platform.Tests.Fakes;

namespace Selskabslojer.Platform.Tests.Application.Features.Sessions;

public sealed class CreateSessionCommandHandlerTests
{
    private static readonly DateTime CreatedAtUtc =
        new(2026, 12, 8, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public async Task Handle_WithValidCommand_CreatesSession()
    {
        // Arrange
        var game = CreateGame();

        var gameRepository = new FakeGameRepository([game]);
        var sessionRepository = new FakeGameSessionRepository(
            [true, false]);

        var codeGenerator = new FakeSessionCodeGenerator(
            ["TAKEN1", "FREE22"]);

        var accessTokenService = new FakeSessionAccessTokenService();
        var gameModule = CreateGameModule();

        var handler = CreateHandler(
            gameRepository,
            sessionRepository,
            codeGenerator,
            accessTokenService,
            gameModule);

        var command = new CreateSessionCommand(
            game.Id,
            "Test Host");

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.True(result.IsSuccess);

        Assert.Equal("FREE22", result.Value.SessionCode);
        Assert.Equal("raw-access-token", result.Value.AccessToken);

        Assert.NotNull(sessionRepository.AddedSession);

        Assert.Equal(
            GameSessionStatus.Lobby,
            sessionRepository.AddedSession.Status);

        var host = Assert.Single(sessionRepository.AddedSession.Members);

        Assert.Equal(SessionMemberRole.Host, host.Role);
        Assert.Equal("Test Host", host.DisplayName);
        Assert.Equal("hashed-access-token", host.TokenHash);
        Assert.Equal(host.Id, result.Value.MemberId);
        Assert.False(gameModule.ReceivedHostParticipates);
        Assert.Equal(game.Configuration.GetRawText(),
            sessionRepository.AddedSession.ConfigurationSnapshot.GetRawText());

        Assert.Equal(2, codeGenerator.GenerateCalls);
    }

    [Fact]
    public async Task Handle_WhenHostChoosesParticipation_PassesChoiceToGameModule()
    {
        // Arrange
        var game = CreateGame();
        var sessionRepository = new FakeGameSessionRepository();
        var gameModule = new FakeGameModule(
            Selskabslojer.Platform.Application.Common.Results.Result<System.Text.Json.JsonElement>.Success(
                System.Text.Json.JsonSerializer.SerializeToElement(new { })),
            supportsHostParticipation: true,
            sessionConfigurationFactory: (_, hostParticipates) =>
                Selskabslojer.Platform.Application.Common.Results.Result<System.Text.Json.JsonElement>.Success(
                    System.Text.Json.JsonSerializer.SerializeToElement(new { hostParticipates })));
        var handler = CreateHandler(
            new FakeGameRepository([game]),
            sessionRepository,
            new FakeSessionCodeGenerator(["FREE22"]),
            new FakeSessionAccessTokenService(),
            gameModule);
        var command = new CreateSessionCommand(
            game.Id,
            "Test Host",
            HostParticipates: true);

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(gameModule.ReceivedHostParticipates);
        Assert.False(game.Configuration.TryGetProperty("hostParticipates", out _));
        Assert.True(
            sessionRepository.AddedSession!.ConfigurationSnapshot
                .GetProperty("hostParticipates").GetBoolean());
    }

    [Fact]
    public async Task Handle_WhenGameDoesNotSupportHostParticipation_ReturnsFailure()
    {
        // Arrange
        var game = CreateGame();
        var sessionRepository = new FakeGameSessionRepository();
        var gameModule = CreateGameModule(supportsHostParticipation: false);
        var handler = CreateHandler(
            new FakeGameRepository([game]),
            sessionRepository,
            new FakeSessionCodeGenerator(),
            new FakeSessionAccessTokenService(),
            gameModule);
        var command = new CreateSessionCommand(
            game.Id,
            "Test Host",
            HostParticipates: true);

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(CreateSessionErrors.HostParticipationNotSupported, result.Error);
        Assert.Null(sessionRepository.AddedSession);
        Assert.Null(gameModule.ReceivedHostParticipates);
    }

    [Fact]
    public async Task Handle_WhenGameDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        var handler = CreateHandler(
            new FakeGameRepository(null),
            new FakeGameSessionRepository(),
            new FakeSessionCodeGenerator(),
            new FakeSessionAccessTokenService());

        var command = new CreateSessionCommand(
            Guid.NewGuid(),
            "Test Host");

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(CreateSessionErrors.GameNotFound, result.Error);
    }

    [Fact]
    public async Task Handle_WhenGameIsNotPublic_ReturnsForbidden()
    {
        // Arrange
        var game = CreateGame(GameVisibility.Private);

        var handler = CreateHandler(
            new FakeGameRepository([game]),
            new FakeGameSessionRepository(),
            new FakeSessionCodeGenerator(),
            new FakeSessionAccessTokenService(),
            CreateGameModule());

        var command = new CreateSessionCommand(
            game.Id,
            "Test Host");

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(CreateSessionErrors.GameNotPublic, result.Error);
    }

    [Fact]
    public async Task Handle_WhenTemplateDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        var game = CreateGame();

        var handler = new CreateSessionCommandHandler(
            new FakeGameRepository([game]),
            new FakeGameSessionRepository(),
            new FakeGameTemplateRegistry(null),
            [CreateGameModule()],
            new FakeSessionCodeGenerator(),
            new FakeSessionAccessTokenService());

        var command = new CreateSessionCommand(
            game.Id,
            "Test Host");

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(CreateSessionErrors.TemplateNotFound, result.Error);
    }

    private static Game CreateGame(
        GameVisibility visibility = GameVisibility.Public)
    {
        using var document = JsonDocument.Parse("{}");

        return new Game(
            "Test Game",
            "Test Description",
            "xor-y",
            document.RootElement,
            visibility,
            CreatedAtUtc);
    }

    private static CreateSessionCommandHandler CreateHandler(
        IGameRepository gameRepository,
        IGameSessionRepository sessionRepository,
        FakeSessionCodeGenerator codeGenerator,
        FakeSessionAccessTokenService accessTokenService,
        FakeGameModule? gameModule = null)
    {
        return new CreateSessionCommandHandler(
            gameRepository,
            sessionRepository,
            new FakeGameTemplateRegistry(
                new GameTemplateDescriptor("xor-y", 1)),
            [gameModule ?? CreateGameModule()],
            codeGenerator,
            accessTokenService);
    }

    private static FakeGameModule CreateGameModule(
        bool supportsHostParticipation = false)
    {
        return new FakeGameModule(
            Selskabslojer.Platform.Application.Common.Results.Result<System.Text.Json.JsonElement>.Success(
                System.Text.Json.JsonSerializer.SerializeToElement(new { })),
            supportsHostParticipation: supportsHostParticipation);
    }

    private sealed class FakeGameTemplateRegistry(
        GameTemplateDescriptor? template) : IGameTemplateRegistry
    {
        public GameTemplateDescriptor? GetByKey(string templateKey)
        {
            return template?.TemplateKey == templateKey ? template : null;
        }
    }

    private sealed class FakeSessionCodeGenerator(
        IEnumerable<string>? codes = null) : ISessionCodeGenerator
    {
        private readonly Queue<string> _codes = new(codes ?? []);

        public int GenerateCalls { get; private set; }

        public string Generate()
        {
            GenerateCalls++;

            return _codes.Dequeue();
        }
    }
}
