using Selskabslojer.Platform.Application.Abstractions.Games;
using Selskabslojer.Platform.Application.Abstractions.Persistence;
using Selskabslojer.Platform.Application.Abstractions.Security;
using Selskabslojer.Platform.Application.Common.Results;
using Selskabslojer.Platform.Domain.Enums;
using System.Text.Json;

namespace Selskabslojer.Platform.Application.Features.Sessions.ExecuteGameAction;

public sealed class ExecuteGameActionCommandHandler(
    IGameSessionRepository sessionRepository,
    IEnumerable<IGameModule> gameModules,
    ISessionAccessTokenService accessTokenService)
{
    public async Task<Result<ExecuteGameActionResult>> Handle(
        ExecuteGameActionCommand command,
        CancellationToken cancellationToken = default)
    {
        // 1. Find session
        var session = await sessionRepository.GetBySessionCodeAsync(
            command.SessionCode.Trim().ToUpperInvariant(),
            cancellationToken);

        if (session is null)
            return Result<ExecuteGameActionResult>.Failure(
                ExecuteGameActionErrors.SessionNotFound);

        if (session.Status != GameSessionStatus.InProgress)
            return Result<ExecuteGameActionResult>.Failure(
                ExecuteGameActionErrors.SessionNotInProgress);

        // 2. Authenticate member
        var accessTokenHash = accessTokenService.Hash(command.AccessToken);

        var member = session.Members.FirstOrDefault(
            m => m.TokenHash == accessTokenHash);

        if (member is null)
            return Result<ExecuteGameActionResult>.Failure(
                ExecuteGameActionErrors.MemberNotFound);

        // 3. Find game module
        var gameModule = gameModules.FirstOrDefault(
            m => m.TemplateKey == session.TemplateKey);

        if (gameModule is null)
            return Result<ExecuteGameActionResult>.Failure(
                ExecuteGameActionErrors.GameModuleNotFound);

        // 4. Map session members to game players
        var players = session.Members
            .Select(m => new GamePlayer(
                m.Id,
                m.DisplayName,
                m.Role))
            .ToList();

        // 5. Find the requesting player
        var requestingPlayer = players.First(
            p => p.MemberId == member.Id);

        // 6. Execute game action
        var gameActionResult = gameModule.ExecuteGameAction(
            session.ConfigurationSnapshot,
            session.State,
            requestingPlayer,
            players,
            command.Action,
            command.Payload);

        if (gameActionResult.IsFailure)
            return Result<ExecuteGameActionResult>.Failure(gameActionResult.Error);

        // 7. Update session state and save
        session.UpdateState(gameActionResult.Value.State);

        if (gameActionResult.Value.IsCompleted)
            session.Complete(DateTime.UtcNow);

        await sessionRepository.UpdateAsync(session, cancellationToken);

        // 8. Generate updated game view
        var gameViewResult = gameModule.GetGameView(
            session.ConfigurationSnapshot,
            session.State,
            requestingPlayer,
            players);

        if (gameViewResult.IsFailure)
            return Result<ExecuteGameActionResult>.Failure(gameViewResult.Error);

        return Result<ExecuteGameActionResult>.Success(
            new ExecuteGameActionResult(
                gameViewResult.Value,
                session.Status));
    }
}

