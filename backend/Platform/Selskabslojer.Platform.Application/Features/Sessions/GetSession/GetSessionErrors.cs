using Selskabslojer.Platform.Application.Common.Results;

namespace Selskabslojer.Platform.Application.Features.Sessions.GetSession;

public static class GetSessionErrors
{
    
    public static readonly Error SessionNotFound =
        new("Sessions.SessionNotFound",
            "The requested session was not found.",
            ErrorType.NotFound);
}
