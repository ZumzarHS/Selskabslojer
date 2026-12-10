using Selskabslojer.Platform.Domain.Entities;

namespace Selskabslojer.Platform.Application.Abstractions.Persistence;

public interface IGameSessionRepository
{
    Task<bool> SessionCodeExistsAsync(
        string sessionCode,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        GameSession session,
        CancellationToken cancellationToken = default);

    Task UpdateAsync(
        GameSession session,
        CancellationToken cancellationToken = default);

    Task<GameSession?> GetBySessionCodeAsync(
        string sessionCode,
        CancellationToken cancellationToken = default);
}
