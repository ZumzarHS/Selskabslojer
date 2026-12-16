using Selskabslojer.Games.XorY.Common;
using Selskabslojer.Games.XorY.State;
using Selskabslojer.Platform.Application.Abstractions.Games;
using Selskabslojer.Platform.Application.Common.Results;
using Selskabslojer.Platform.Domain.Enums;
using System.Text.Json;

namespace Selskabslojer.Games.XorY.Actions;

public static class RevealAnswer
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

        // 2. Verify that the player is part of the session and only a host can reveal the answer
        if (!players.Any(p => p.MemberId == player.MemberId))
            return Result<GameActionResult>.Failure(XorYGameErrors.PlayerNotFound);

        if (player.Role != SessionMemberRole.Host)
            return Result<GameActionResult>.Failure(XorYGameErrors.HostOnlyAction);

        // 3. Check if the answer has already been revealed
        if (gameState.IsRevealed)
            return Result<GameActionResult>.Failure(XorYGameErrors.AnswerAlreadyRevealed);

        // 4. Update game state to reveal the answer
        var updatedState = new GameState(
            CurrentQuestionIndex: gameState.CurrentQuestionIndex,
            IsRevealed: true,
            Answers: gameState.Answers);

        return Result<GameActionResult>.Success(
            new GameActionResult(
                State: XorYGameSerializer.Serialize(updatedState),
                IsCompleted: false));
    }
}
