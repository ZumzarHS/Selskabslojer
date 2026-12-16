using Selskabslojer.Platform.Application.Common.Results;

namespace Selskabslojer.Platform.Application.Features.Sessions.ExecuteGameAction;

public static class ExecuteGameActionErrors
{
    public static readonly Error SessionNotFound =
        new("Sessions.SessionNotFound",
            "The requested session was not found.",
            ErrorType.NotFound);

    public static readonly Error MemberNotFound =
        new("Sessions.MemberNotFound",
            "The provided access token is not valid for this session.",
            ErrorType.Forbidden);

    public static readonly Error GameModuleNotFound =
        new("Sessions.GameModuleNotFound",
            "The game module for this session could not be found.",
            ErrorType.Failure);

    public static readonly Error SessionNotInProgress =
        new("Sessions.SessionNotInProgress",
            "The session is not in progress.",
            ErrorType.Failure);
}