using Microsoft.EntityFrameworkCore;
using Selskabslojer.Platform.Application.Abstractions.Persistence;
using Selskabslojer.Platform.Domain.Entities;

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
}