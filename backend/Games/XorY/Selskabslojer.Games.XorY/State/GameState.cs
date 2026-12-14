namespace Selskabslojer.Games.XorY.State;

public sealed record GameState(
    int CurrentQuestionIndex,
    bool IsRevealed,
    IReadOnlyList<PlayerAnswer> Answers);
