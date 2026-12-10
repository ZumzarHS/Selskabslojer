using Selskabslojer.Platform.Application.Abstractions.Persistence;
using Selskabslojer.Platform.Application.Common.Results;

namespace Selskabslojer.Platform.Application.Features.Sessions.GetSession;

public sealed class GetSessionQueryHandler(IGameSessionRepository sessionRepository)
{
    public async Task<Result<GetSessionResult>> Handle(
        GetSessionQuery query,
        CancellationToken cancellationToken = default)
    {
        // 1. Find session
        var session = await sessionRepository.GetBySessionCodeAsync(
            query.SessionCode.Trim().ToUpperInvariant(),
            cancellationToken);

        if (session is null)
            return Result<GetSessionResult>.Failure(
                GetSessionErrors.SessionNotFound);

        // 2. Return result
        var members = session.Members
            .Select(member => new SessionMemberResult(
                member.Id,
                member.DisplayName,
                member.Role,
                member.ConnectionStatus))
            .ToList();

        var result = new GetSessionResult(
            session.Id,
            session.SessionCode,
            session.GameId,
            session.Status,
            session.TemplateKey,
            members);

        return Result<GetSessionResult>.Success(result);
    }
}