using Selskabslojer.Platform.Application.Abstractions.Games;
using Selskabslojer.Platform.Application.Abstractions.Persistence;
using Selskabslojer.Platform.Application.Abstractions.Security;
using Selskabslojer.Platform.Application.Common.Results;
using Selskabslojer.Platform.Domain.Enums;

namespace Selskabslojer.Platform.Application.Features.Sessions.GetGameState;
public sealed class GetGameStateQueryHandler(
    IGameSessionRepository sessionRepository,
    IEnumerable<IGameModule> gameModules,
    ISessionAccessTokenService accessTokenService)
{
    public async Task<Result<GetGameStateResult>> Handle(
        GetGameStateQuery query,
        CancellationToken cancellationToken = default) 
    {
        // 1. Find session
        var session = await sessionRepository.GetBySessionCodeAsync(
            query.SessionCode.Trim().ToUpperInvariant(),
            cancellationToken);

        if (session is null)
            return Result<GetGameStateResult>.Failure(
                GetGameStateErrors.SessionNotFound);

        if (session.Status is not GameSessionStatus.InProgress and not GameSessionStatus.Completed)
            return Result<GetGameStateResult>.Failure(
                GetGameStateErrors.SessionNotInProgress);

        // 2. Authenticate member
        var accessTokenHash = accessTokenService.Hash(query.AccessToken);

        var member = session.Members.FirstOrDefault(
            m => m.TokenHash == accessTokenHash);
            
        if (member is null)
            return Result<GetGameStateResult>.Failure(
                GetGameStateErrors.MemberNotFound);

        // 3. Find game module
        var gameModule = gameModules.FirstOrDefault(
            m => m.TemplateKey == session.TemplateKey);

        if (gameModule is null)
            return Result<GetGameStateResult>.Failure(
                GetGameStateErrors.GameModuleNotFound);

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

        // 6. Get player-specific game view
        var gameViewResult = gameModule.GetGameView(
            session.ConfigurationSnapshot,
            session.State,
            requestingPlayer,
            players);

        if (gameViewResult.IsFailure)
            return Result<GetGameStateResult>.Failure(gameViewResult.Error);

        return Result<GetGameStateResult>.Success(
            new GetGameStateResult(gameViewResult.Value, session.Status));
    }
}

