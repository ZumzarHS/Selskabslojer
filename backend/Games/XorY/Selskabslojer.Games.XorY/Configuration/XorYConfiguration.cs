namespace Selskabslojer.Games.XorY.Configuration;

public sealed record XorYConfiguration(
    string OptionX,
    string OptionY,
    IReadOnlyList<XorYQuestion> Questions,
    bool HostParticipates = false);
