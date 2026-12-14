using Selskabslojer.Platform.Application.Abstractions.Games;
using Selskabslojer.Platform.Application.Abstractions.Persistence;
using Selskabslojer.Platform.Application.Common.Results;
using Selskabslojer.Platform.Domain.Enums;

namespace Selskabslojer.Platform.Application.Features.Sessions.StartSession
{
    public sealed class StartSessionCommandHandler(
        IGameSessionRepository sessionRepository,
        IEnumerable<IGameModule> gameModules)
    {
        public async Task<Result> Handle(
       StartSessionCommand command,
       CancellationToken cancellationToken = default)
        {
            // 1. Find session
            var session = await sessionRepository.GetBySessionCodeAsync(
                command.SessionCode.Trim().ToUpperInvariant(),
                cancellationToken);

            if (session is null)
                return Result.Failure(
                    StartSessionErrors.SessionNotFound);

            // 2. Check lobby state
            if (session.Status != GameSessionStatus.Lobby)
                return Result.Failure(
                    StartSessionErrors.SessionAlreadyStarted);

            // 3. Find gamemodule
            var gameModule = gameModules.FirstOrDefault(
                m => m.TemplateKey == session.TemplateKey);

            if (gameModule is null)
                return Result.Failure(
                    StartSessionErrors.GameModuleNotFound);

            // 4. Create gameplayer list
            var players = session.Members
                .Select(m => new GamePlayer(
                    m.Id,
                    m.DisplayName,
                    m.Role))
                .ToList();

            // 5. Initialize game state
            var gameState = gameModule.Initialize(
                session.ConfigurationSnapshot, 
                players);

            if (gameState.IsFailure)
                return Result.Failure(gameState.Error);

            // 6. Start session and save
            session.Start(DateTime.UtcNow);
            session.UpdateState(gameState.Value);

            await sessionRepository.UpdateAsync(session, cancellationToken);
            
            return Result.Success();
        }
    }
}
