using Selskabslojer.Platform.Domain.Enums;

namespace Selskabslojer.Platform.Application.Features.Sessions.GetSession;

public sealed record GetSessionResult(
    Guid SessionId,
    string SessionCode,
    Guid GameId,
    GameSessionStatus Status,
    string TemplateKey,
    IReadOnlyCollection<SessionMemberResult> Members);
