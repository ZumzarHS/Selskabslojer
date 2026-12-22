using Selskabslojer.Platform.Application.Common.Results;

namespace Selskabslojer.Platform.Application.Features.Sessions.CreateSession;

public static class CreateSessionErrors
{
    public static readonly Error GameNotFound =
        new("Sessions.GameNotFound",
            "The requested game was not found.",
            ErrorType.NotFound);

    public static readonly Error GameNotPublic =
        new("Sessions.GameNotPublic",
            "The requested game is not public.",
            ErrorType.Forbidden);

    public static readonly Error TemplateNotFound =
        new("Sessions.TemplateNotFound",
            "The game template is not registered.",
            ErrorType.NotFound);

    public static readonly Error HostParticipationNotSupported =
        new("Sessions.HostParticipationNotSupported",
            "The selected game does not support host participation.",
            ErrorType.Validation);

    public static readonly Error SessionCodeGenerationFailed =
        new("Sessions.SessionCodeGenerationFailed",
            "A unique session code could not be generated.",
            ErrorType.Conflict);
}