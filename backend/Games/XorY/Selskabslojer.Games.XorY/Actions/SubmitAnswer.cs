using Selskabslojer.Games.XorY.Common;
using Selskabslojer.Platform.Domain.Enums;
using Selskabslojer.Platform.Application.Abstractions.Games;
using Selskabslojer.Platform.Application.Common.Results;
using Selskabslojer.Games.XorY.State;
using System.Text.Json;

namespace Selskabslojer.Games.XorY.Actions;
public static class SubmitAnswer
{
    public static Result<GameActionResult> Execute(
        JsonElement configuration,
        JsonElement state,
        GamePlayer player,
        IReadOnlyCollection<GamePlayer> players,
        JsonElement payload)
    {
        // 1. Deserialize configuration, state and payload.
        var configurationResult =
            XorYGameSerializer.DeserializeConfiguration(configuration);

        if (configurationResult.IsFailure)
            return Result<GameActionResult>.Failure(configurationResult.Error);

        var stateResult =
            XorYGameSerializer.DeserializeState(state);

        if (stateResult.IsFailure)
            return Result<GameActionResult>.Failure(stateResult.Error);

        var payloadResult =
            XorYGameSerializer.DeserializeSubmitAnswerPayload(payload);

        if (payloadResult.IsFailure)
            return Result<GameActionResult>.Failure(payloadResult.Error);

        var submitAnswerPayload = payloadResult.Value;

        // 2. Extract deserialized objects.
        var gameConfiguration = configurationResult.Value;
        var gameState = stateResult.Value;

        // 3. Validate configuration and state.
        var configurationValidation =
            XorYGameValidator.ValidateConfiguration(gameConfiguration);

        if (configurationValidation.IsFailure)
            return Result<GameActionResult>.Failure(configurationValidation.Error);

        var stateValidation =
            XorYGameValidator.ValidateState(gameState, gameConfiguration);

        if (stateValidation.IsFailure)
            return Result<GameActionResult>.Failure(stateValidation.Error);

        // 4. Validate that the player is allowed to answer.
        if (!players.Any(p => p.MemberId == player.MemberId))
            return Result<GameActionResult>.Failure(XorYGameErrors.PlayerNotFound);

        if (player.Role != SessionMemberRole.Player &&
            !(player.Role == SessionMemberRole.Host && gameConfiguration.HostParticipates))
        {
            return Result<GameActionResult>.Failure(XorYGameErrors.AnswerNotAllowed);
        }

        // 5. Validate that the answer is X or Y.
        if (gameState.IsRevealed)
            return Result<GameActionResult>.Failure(XorYGameErrors.AnswerNotAllowed);

        if (submitAnswerPayload.Answer is not ("X" or "Y"))
            return Result<GameActionResult>.Failure(XorYGameErrors.InvalidAnswer);

        if (gameState.Answers.Any(a => a.MemberId == player.MemberId))
            return Result<GameActionResult>.Failure(XorYGameErrors.AnswerAlreadySubmitted);

        // 6. Create and return updated state.
        var updatedAnswers = gameState.Answers
            .Append(new PlayerAnswer(
            MemberId: player.MemberId,
            Answer: submitAnswerPayload.Answer));

        var updatedState = new GameState(
            CurrentQuestionIndex: gameState.CurrentQuestionIndex,
            IsRevealed: gameState.IsRevealed,
            Answers: [.. updatedAnswers]);

        return Result<GameActionResult>.Success(
            new GameActionResult(
                State: XorYGameSerializer.Serialize(updatedState),
                IsCompleted: false));
    }
}
