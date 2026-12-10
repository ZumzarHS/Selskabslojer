using Selskabslojer.Platform.Application.Abstractions.Persistence;
using Selskabslojer.Platform.Application.Abstractions.Security;
using Selskabslojer.Platform.Application.Common.Results;
using Selskabslojer.Platform.Domain.Entities;
using Selskabslojer.Platform.Domain.Enums;

namespace Selskabslojer.Platform.Application.Features.Sessions.JoinSession;

public sealed class JoinSessionCommandHandler(
    IGameSessionRepository sessionRepository,
    ISessionAccessTokenService accessTokenService)
{
    public async Task<Result<JoinSessionResult>> Handle(
        JoinSessionCommand command,
        CancellationToken cancellationToken = default)
    {
        // 1. Find session
        var session = await sessionRepository.GetBySessionCodeAsync(
            command.SessionCode,
            cancellationToken);

        if (session is null)
            return Result<JoinSessionResult>.Failure(
                JoinSessionErrors.SessionNotFound);

        // 2. Check lobby state
        if (session.Status != GameSessionStatus.Lobby)
            return Result<JoinSessionResult>.Failure(
                JoinSessionErrors.SessionNotJoinable);

        // 3. Validate display name
        var displayName = command.DisplayName?.Trim();

        if (string.IsNullOrWhiteSpace(displayName))
            return Result<JoinSessionResult>.Failure(
                JoinSessionErrors.DisplayNameInvalid);

        // 4. Check if display name is already taken
        if (session.Members.Any(m =>
            string.Equals(m.DisplayName, displayName, StringComparison.OrdinalIgnoreCase)))
        {
            return Result<JoinSessionResult>.Failure(
                JoinSessionErrors.DisplayNameTaken);
        }

        // 5. Generate access token
        var accessToken = accessTokenService.Generate();

        // 6. Add player to session
        var player = session.AddPlayer(
            displayName, 
            accessToken.TokenHash, 
            DateTime.UtcNow);

        // 7. Save session
        await sessionRepository.UpdateAsync(session, cancellationToken);

        // 8. Return result
        var result = new JoinSessionResult(
            session.Id,
            player.Id,
            accessToken.Token);

        return Result<JoinSessionResult>.Success(result);
    }
}