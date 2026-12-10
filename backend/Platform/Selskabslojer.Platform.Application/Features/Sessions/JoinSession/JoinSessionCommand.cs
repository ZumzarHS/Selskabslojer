namespace Selskabslojer.Platform.Application.Features.Sessions.JoinSession;
public sealed record JoinSessionCommand(
       string SessionCode,
       string DisplayName);
