using Selskabslojer.Platform.Application.Common.Results;

namespace Selskabslojer.Games.XorY;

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
}