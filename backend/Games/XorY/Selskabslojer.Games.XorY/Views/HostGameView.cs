namespace Selskabslojer.Games.XorY.Views;

public sealed record HostGameView(
    string Question,
    string OptionX,
    string OptionY,
    bool IsRevealed,
    int AnsweredCount,
    int TotalPlayers,
    string? CorrectAnswer,
    string? Explanation,
    int? AnswerCountX,
    int? AnswerCountY,
    string? MyAnswer = null);
