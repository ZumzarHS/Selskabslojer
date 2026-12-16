using Selskabslojer.Platform.Application.Common.Results;

namespace Selskabslojer.Games.XorY.Common;

public static class XorYGameErrors
{
    public static readonly Error InvalidConfiguration =
        new(
            "XorY.InvalidConfiguration",
            "The X or Y game configuration is invalid.",
            ErrorType.Validation);
    public static readonly Error InvalidState =
        new(
            "XorY.InvalidState",
            "The X or Y game state is invalid.",
            ErrorType.Validation);

    public static readonly Error InvalidAction =
       new(
           "XorY.InvalidAction",
           "The X or Y game action is invalid.",
           ErrorType.Validation);

    public static readonly Error AnswerAlreadySubmitted =
       new(
           "XorY.AnswerAlreadySubmitted",
           "The player has already submitted an answer.",
           ErrorType.Validation);

    public static readonly Error AnswerNotAllowed =
       new(
           "XorY.AnswerNotAllowed",
           "The player is not allowed to submit an answer at this time.",
           ErrorType.Validation);

    public static readonly Error HostOnlyAction =
       new(
           "XorY.HostOnlyAction",
           "Only the host can reveal the answer.",
           ErrorType.Validation);

    public static readonly Error AnswerAlreadyRevealed =
       new(
           "XorY.AnswerAlreadyRevealed",
           "The answer has already been revealed.",
           ErrorType.Validation);

    public static readonly Error AnswerNotRevealed =
       new(
           "XorY.AnswerNotRevealed",
           "The answer has not been revealed yet.",
           ErrorType.Validation);

    public static readonly Error PlayerNotFound =
       new(
           "XorY.PlayerNotFound",
           "The specified player was not found.",
           ErrorType.Validation);

    public static readonly Error InvalidAnswer =
    new(
        "XorY.InvalidAnswer",
        "The submitted answer must be either X or Y.",
        ErrorType.Validation);
}