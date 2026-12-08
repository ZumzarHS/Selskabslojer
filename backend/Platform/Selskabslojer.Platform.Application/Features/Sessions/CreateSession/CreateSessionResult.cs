namespace Selskabslojer.Platform.Application.Features.Sessions.CreateSession;

public sealed record CreateSessionResult(
    Guid SessionId,
    string SessionCode,
    string HostAccessToken);