using Microsoft.EntityFrameworkCore;
using Selskabslojer.Platform.Application.Abstractions.Persistence;
using Selskabslojer.Platform.Domain.Entities;
using Selskabslojer.Platform.Domain.Enums;

namespace Selskabslojer.Platform.Infrastructure.Persistence.Repositories;

public sealed class GameRepository(AppDbContext context) : IGameRepository
{
    public Task<Game?> GetByIdAsync(
        Guid gameId,
        CancellationToken cancellationToken = default)
    {
        return context.Games
            .FirstOrDefaultAsync(
                game => game.Id == gameId,
                cancellationToken);
    }

    public async Task<IReadOnlyCollection<Game>> GetPublicGamesAsync(
        CancellationToken cancellationToken = default)
    {
        return await context.Games
        .Where(game => game.Visibility == GameVisibility.Public)
        .OrderBy(game => game.Title)
        .ToListAsync(cancellationToken);
    }
}