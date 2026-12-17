using Selskabslojer.Platform.Application.Abstractions.Persistence;
using Selskabslojer.Platform.Domain.Entities;

namespace Selskabslojer.Platform.Application.Features.Games.GetGames
{
    public sealed class GetGamesQueryHandler(
        IGameRepository gameRepository)
    {
        public async Task<IReadOnlyCollection<Game>> Handle(
            GetGamesQuery query,
            CancellationToken cancellationToken = default)
        {
            return await gameRepository.GetPublicGamesAsync(cancellationToken);
        }
    }
}
