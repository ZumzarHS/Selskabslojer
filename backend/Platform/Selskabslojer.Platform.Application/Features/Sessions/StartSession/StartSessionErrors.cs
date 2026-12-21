using Selskabslojer.Platform.Application.Common.Results;

namespace Selskabslojer.Platform.Application.Features.Sessions.StartSession
{
    public static class StartSessionErrors
    {
        public static readonly Error SessionNotFound =
        new(
            "StartSession.SessionNotFound",
            "The requested session was not found.",
            ErrorType.NotFound);

        public static readonly Error SessionAlreadyStarted =
            new(
                "StartSession.SessionAlreadyStarted",
                "The session has already been started.",
                ErrorType.Conflict);

        public static readonly Error GameModuleNotFound =
            new(
                "StartSession.GameModuleNotFound",
                "The game module could not be found.",
                ErrorType.Failure);

        public static readonly Error MemberNotFound =
         new(
             "StartSession.MemberNotFound",
             "The member could not be found.",
             ErrorType.NotFound);

        public static readonly Error MemberNotHost =
            new(
                "StartSession.MemberNotHost",
                "The member is not the host of the session.",
                ErrorType.Failure);
    }
}
