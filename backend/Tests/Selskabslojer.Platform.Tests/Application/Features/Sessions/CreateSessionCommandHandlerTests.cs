
using System.Text.Json;
using Selskabslojer.Platform.Application.Abstractions.Games;
using Selskabslojer.Platform.Application.Abstractions.Persistence;
using Selskabslojer.Platform.Application.Abstractions.Security;
using Selskabslojer.Platform.Application.Abstractions.Sessions;
using Selskabslojer.Platform.Application.Common.Security;
using Selskabslojer.Platform.Application.Features.Sessions.CreateSession;
using Selskabslojer.Platform.Contracts.Games;
using Selskabslojer.Platform.Domain.Entities;
using Selskabslojer.Platform.Domain.Enums;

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

        var gameRepository = new FakeGameRepository(game);
        var sessionRepository = new FakeGameSessionRepository(
            [true, false]);

        var codeGenerator = new FakeSessionCodeGenerator(
            ["TAKEN1", "FREE22"]);

        var accessTokenService = new FakeSessionAccessTokenService();

        var handler = CreateHandler(
            gameRepository,
            sessionRepository,
            codeGenerator,
            accessTokenService);

        var command = new CreateSessionCommand(
            game.Id,
            "Test Host");

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.True(result.IsSuccess);

        Assert.Equal("FREE22", result.Value.SessionCode);
        Assert.Equal("test-access-token", result.Value.HostAccessToken);

        Assert.NotNull(sessionRepository.AddedSession);

        Assert.Equal(
            GameSessionStatus.Lobby,
            sessionRepository.AddedSession.Status);

        var host = Assert.Single(sessionRepository.AddedSession.Members);

        Assert.Equal(SessionMemberRole.Host, host.Role);
        Assert.Equal("Test Host", host.DisplayName);
        Assert.Equal("test-token-hash", host.TokenHash);

        Assert.Equal(2, codeGenerator.GenerateCalls);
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
            new FakeGameRepository(game),
            new FakeGameSessionRepository(),
            new FakeSessionCodeGenerator(),
            new FakeSessionAccessTokenService());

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
            new FakeGameRepository(game),
            new FakeGameSessionRepository(),
            new FakeGameTemplateRegistry(null),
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
        FakeSessionAccessTokenService accessTokenService)
    {
        return new CreateSessionCommandHandler(
            gameRepository,
            sessionRepository,
            new FakeGameTemplateRegistry(
                new GameTemplateDescriptor("xor-y", 1)),
            codeGenerator,
            accessTokenService);
    }

    private sealed class FakeGameRepository(Game? game) : IGameRepository
    {
        public Task<Game?> GetByIdAsync(
            Guid gameId,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(
                game?.Id == gameId ? game : null);
        }
    }

    private sealed class FakeGameSessionRepository(
        IEnumerable<bool>? codeExists = null) : IGameSessionRepository
    {
        private readonly Queue<bool> _codeExists =
            new(codeExists ?? []);

        public GameSession? AddedSession { get; private set; }

        public Task<bool> SessionCodeExistsAsync(
            string sessionCode,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(
                _codeExists.Count > 0 && _codeExists.Dequeue());
        }

        public Task AddAsync(
            GameSession session,
            CancellationToken cancellationToken = default)
        {
            AddedSession = session;
            return Task.CompletedTask;
        }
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

    private sealed class FakeSessionAccessTokenService
        : ISessionAccessTokenService
    {
        public SessionAccessToken Generate()
        {
            return new SessionAccessToken(
                "test-access-token",
                "test-token-hash");
        }
    }
}
