using Selskabslojer.Platform.Application.Common.Results;

namespace Selskabslojer.Platform.Application.Features.Sessions.JoinSession;

public static class JoinSessionErrors
{
    public static readonly Error SessionNotFound =
        new("Sessions.SessionNotFound",
            "The requested session was not found.",
            ErrorType.NotFound);

    public static readonly Error SessionNotJoinable =
        new("Sessions.SessionNotJoinable",
            "The requested session is not joinable.",
            ErrorType.Conflict);

    public static readonly Error DisplayNameTaken =
        new("Sessions.DisplayNameTaken",
            "The requested display name is already taken.",
            ErrorType.Conflict);

    public static readonly Error DisplayNameInvalid =
       new("Sessions.DisplayNameInvalid",
           "The display name cannot be empty.",
           ErrorType.Validation);
}