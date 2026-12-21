namespace Selskabslojer.Platform.Application.Features.Sessions.StartSession;
    
public sealed record StartSessionCommand(string SessionCode, string AccessToken);