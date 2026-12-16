using Selskabslojer.Games.XorY.Common;
using Selskabslojer.Games.XorY.State;
using Selskabslojer.Platform.Domain.Enums;
using Selskabslojer.Platform.Application.Abstractions.Games;
using Selskabslojer.Platform.Application.Common.Results;
using System.Text.Json;

namespace Selskabslojer.Games.XorY.Actions;

public static class NextQuestion
{
    public static Result<GameActionResult> Execute(
        JsonElement configuration,
        JsonElement state,
        GamePlayer player,
        IReadOnlyCollection<GamePlayer> players)
    {
        // 1. Deserialize and validate configuration and state
        var configurationResult =
            XorYGameSerializer.DeserializeConfiguration(configuration);

        if (configurationResult.IsFailure)
            return Result<GameActionResult>.Failure(configurationResult.Error);

        var stateResult = XorYGameSerializer.DeserializeState(state);

        if (stateResult.IsFailure)
            return Result<GameActionResult>.Failure(stateResult.Error);

        var gameConfiguration = configurationResult.Value;
        var gameState = stateResult.Value;

        var configurationValidation =
            XorYGameValidator.ValidateConfiguration(gameConfiguration);

        if (configurationValidation.IsFailure)
            return Result<GameActionResult>.Failure(configurationValidation.Error);

        var stateValidation =
            XorYGameValidator.ValidateState(gameState, gameConfiguration);

        if (stateValidation.IsFailure)
            return Result<GameActionResult>.Failure(stateValidation.Error);

        // 2. Verify that the player is part of the session and only the host can advance
        if (!players.Any(p => p.MemberId == player.MemberId))
            return Result<GameActionResult>.Failure(XorYGameErrors.PlayerNotFound);

        if (player.Role != SessionMemberRole.Host)
            return Result<GameActionResult>.Failure(XorYGameErrors.HostOnlyAction);

        if (!gameState.IsRevealed)
            return Result<GameActionResult>.Failure(XorYGameErrors.AnswerNotRevealed);

        // 3. Check if the current question is the last question
        if (gameState.CurrentQuestionIndex >= gameConfiguration.Questions.Count - 1)
            return Result<GameActionResult>.Success(new GameActionResult(state, true));

        // 4. Advance to the next question and reset the state
        var updatedState = new GameState(
            CurrentQuestionIndex: gameState.CurrentQuestionIndex + 1,
            IsRevealed: false,
            Answers: []);

        return Result<GameActionResult>.Success(
            new GameActionResult(
                State: XorYGameSerializer.Serialize(updatedState),
                IsCompleted: false));
    }
}
