
using Selskabslojer.Platform.Application.Abstractions.Persistence;
using Selskabslojer.Platform.Domain.Entities;

namespace Selskabslojer.Platform.Tests.Fakes;

public sealed class FakeGameSessionRepository(
    IEnumerable<bool>? codeExists = null,
    GameSession? session = null) : IGameSessionRepository
{
    private readonly Queue<bool> _codeExists = new(codeExists ?? []);

    public GameSession? Session { get; set; } = session;

    public GameSession? AddedSession { get; private set; }

    public int UpdateCallCount { get; private set; }

    public Task<bool> SessionCodeExistsAsync(
        string sessionCode,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(
            _codeExists.Count > 0 && _codeExists.Dequeue());
    }

    public Task<GameSession?> GetBySessionCodeAsync(
        string sessionCode,
        CancellationToken cancellationToken = default)
    {
        var result = Session?.SessionCode == sessionCode
            ? Session
            : null;

        return Task.FromResult(result);
    }

    public Task AddAsync(
        GameSession session,
        CancellationToken cancellationToken = default)
    {
        AddedSession = session;
        return Task.CompletedTask;
    }

    public Task UpdateAsync(
        GameSession session,
        CancellationToken cancellationToken = default)
    {
        Session = session;
        UpdateCallCount++;

        return Task.CompletedTask;
    }
}
