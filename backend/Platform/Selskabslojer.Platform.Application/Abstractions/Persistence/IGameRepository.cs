using Selskabslojer.Platform.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Selskabslojer.Platform.Application.Abstractions.Persistence;

public interface IGameRepository
{
    Task<Game?> GetByIdAsync(
        Guid gameId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<Game>> GetPublicGamesAsync(
    CancellationToken cancellationToken = default);
}


