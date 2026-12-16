namespace Selskabslojer.Games.XorY.Views;

public sealed record PlayerGameView(
    string OptionX,
    string OptionY,
    bool IsRevealed,
    string? MyAnswer,
    string? CorrectAnswer,
    string? Explanation);