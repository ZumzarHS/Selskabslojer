namespace Selskabslojer.Games.XorY.Configuration;
  public sealed record XorYQuestion(
        string Text,
        string CorrectAnswer,
        string? Explanation = null);
