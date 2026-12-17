using Selskabslojer.Platform.Application.Abstractions.Persistence;
using Selskabslojer.Platform.Domain.Entities;
using Selskabslojer.Platform.Domain.Enums;

namespace Selskabslojer.Platform.Tests.Fakes
{
    public sealed class FakeGameRepository(IEnumerable<Game>? games = null) : IGameRepository
    {
        private readonly List<Game> _games = games?.ToList() ?? [];

        public Task<Game?> GetByIdAsync(
            Guid gameId,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(
                _games.FirstOrDefault(game => game.Id == gameId));
        }

        public Task<IReadOnlyCollection<Game>> GetPublicGamesAsync(
            CancellationToken cancellationToken = default)
        {
            IReadOnlyCollection<Game> games = _games
                .Where(game => game.Visibility == GameVisibility.Public)
                .OrderBy(game => game.Title)
                .ToList();

            return Task.FromResult(games);
        }
    }
}
