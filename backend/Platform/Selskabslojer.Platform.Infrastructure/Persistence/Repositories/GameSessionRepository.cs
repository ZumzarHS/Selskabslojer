using Microsoft.EntityFrameworkCore;
using Selskabslojer.Platform.Application.Abstractions.Persistence;
using Selskabslojer.Platform.Domain.Entities;

namespace Selskabslojer.Platform.Infrastructure.Persistence.Repositories;

public sealed class GameSessionRepository(AppDbContext context)
    : IGameSessionRepository
{
    public Task<bool> SessionCodeExistsAsync(
        string sessionCode,
        CancellationToken cancellationToken = default)
    {
        return context.GameSessions
            .AnyAsync(
                session => session.SessionCode == sessionCode,
                cancellationToken);
    }

    public async Task AddAsync(
        GameSession session,
        CancellationToken cancellationToken = default)
    {
        await context.GameSessions.AddAsync(session, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(
        GameSession session,
        CancellationToken cancellationToken = default)
    {
            await context.SaveChangesAsync(cancellationToken);
    }

    public Task<GameSession?> GetBySessionCodeAsync(
        string sessionCode,
        CancellationToken cancellationToken = default)
        {
            return context.GameSessions
                .Include(session => session.Members)
                .FirstOrDefaultAsync(
                    session => session.SessionCode == sessionCode,
                    cancellationToken);
        }
}
