namespace Selskabslojer.Platform.Application.Features.Sessions.JoinSession;

public sealed record JoinSessionResult(
       Guid SessionId,
       Guid MemberId,
       string AccessToken);
