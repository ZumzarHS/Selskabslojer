using Selskabslojer.Games.XorY.Actions;
using Selskabslojer.Games.XorY.Common;
using Selskabslojer.Games.XorY.Configuration;
using Selskabslojer.Games.XorY.State;
using Selskabslojer.Games.XorY.Views;
using Selskabslojer.Platform.Application.Abstractions.Games;
using Selskabslojer.Platform.Application.Common.Results;
using Selskabslojer.Platform.Domain.Enums;
using System.Text.Json;

namespace Selskabslojer.Games.XorY;

public sealed class XorYGameModule : IGameModule
{
    private static readonly JsonSerializerOptions SerializerOptions =
        new(JsonSerializerDefaults.Web);

    public string TemplateKey => "xor-y";

    public Result<JsonElement> Initialize(
          JsonElement configuration,
          IReadOnlyCollection<GamePlayer> players)
    {
        // 1. Deserialize Configuration
        var configurationResult = XorYGameSerializer.DeserializeConfiguration(configuration);

        if (configurationResult.IsFailure)
            return Result<JsonElement>.Failure(configurationResult.Error);

        var gameConfiguration = configurationResult.Value;

        // 2. Validate Configuration
        var validationResult = XorYGameValidator.ValidateConfiguration(gameConfiguration);

        if (validationResult.IsFailure)
            return Result<JsonElement>.Failure(validationResult.Error);

        // 3. Initialize Game State
        var initialState = new GameState(
            CurrentQuestionIndex: 0,
            IsRevealed: false,
            Answers: []);

        // 4. Serialize Initial State
        var state = JsonSerializer.SerializeToElement(
            initialState,
            SerializerOptions);

        return Result<JsonElement>.Success(state);
    }

    public Result<JsonElement> GetGameView(
         JsonElement configuration,
         JsonElement state,
         GamePlayer player,
         IReadOnlyCollection<GamePlayer> players)
    {
        // 1. Load and validate the game configuration
        var configurationResult = XorYGameSerializer.DeserializeConfiguration(configuration);

        if (configurationResult.IsFailure)
            return Result<JsonElement>.Failure(configurationResult.Error);

        var gameConfiguration = configurationResult.Value;

        var validationResult = XorYGameValidator.ValidateConfiguration(gameConfiguration);

        if (validationResult.IsFailure)
            return Result<JsonElement>.Failure(validationResult.Error);

        // 2. Load and validate the current game state
        var stateResult = XorYGameSerializer.DeserializeState(state);

        if (stateResult.IsFailure)
            return Result<JsonElement>.Failure(stateResult.Error);

        var gameState = stateResult.Value;

        var stateValidation = XorYGameValidator.ValidateState(gameState, gameConfiguration);

        if (stateValidation.IsFailure)
            return Result<JsonElement>.Failure(stateValidation.Error);

        // 3. Generate a player-specific view
        object view;

        if (player.Role == SessionMemberRole.Host)
        {
            view = CreateHostView(gameConfiguration, gameState, players);
        }
        else
        {
            view = CreatePlayerView(gameConfiguration, gameState, player);
        }

        // 4. Serialize the view
        var viewElement = JsonSerializer.SerializeToElement(
            view,
            SerializerOptions);

        return Result<JsonElement>.Success(viewElement);
    }

    private static HostGameView CreateHostView(
        XorYConfiguration configuration,
        GameState state,
        IReadOnlyCollection<GamePlayer> players)
    {
        var currentQuestion = configuration.Questions[state.CurrentQuestionIndex];

        var answeredCount = state.Answers.Count;

        var answerCountX = state.Answers.Count(a => a.Answer == "X");
        var answerCountY = state.Answers.Count(a => a.Answer == "Y");

        return new HostGameView(
            Question: currentQuestion.Text,
            OptionX: configuration.OptionX,
            OptionY: configuration.OptionY,
            IsRevealed: state.IsRevealed,
            AnsweredCount: answeredCount,
            TotalPlayers: players.Count,
            CorrectAnswer: state.IsRevealed ? currentQuestion.CorrectAnswer : null,
            Explanation: state.IsRevealed ? currentQuestion.Explanation : null,
            AnswerCountX: state.IsRevealed ? answerCountX : null,
            AnswerCountY: state.IsRevealed ? answerCountY : null);
    }

    private static PlayerGameView CreatePlayerView(
    XorYConfiguration configuration,
    GameState state,
    GamePlayer player)
    {
        var myAnswer = state.Answers
            .FirstOrDefault(a => a.MemberId == player.MemberId);

        var currentQuestion = configuration.Questions[state.CurrentQuestionIndex];

        return new PlayerGameView(
            OptionX: configuration.OptionX,
            OptionY: configuration.OptionY,
            IsRevealed: state.IsRevealed,
            MyAnswer: myAnswer?.Answer,
            CorrectAnswer: state.IsRevealed ? currentQuestion.CorrectAnswer : null,
            Explanation: state.IsRevealed ? currentQuestion.Explanation : null);
    }


    public Result<GameActionResult> ExecuteGameAction(
        JsonElement configuration,
        JsonElement state,
        GamePlayer player,
        IReadOnlyCollection<GamePlayer> players,
        string action,
        JsonElement payload)
    {
        var result = action switch
        {
            "SubmitAnswer" => SubmitAnswer.Execute(
                configuration,
                state,
                player,
                players,
                payload),

            "RevealAnswer" => RevealAnswer.Execute(
                configuration,
                state,
                player,
                players),

            _ => Result<JsonElement>.Failure(
                XorYGameErrors.InvalidAction)
        };
        if (result.IsFailure)
            return Result<GameActionResult>.Failure(result.Error);

        return Result<GameActionResult>.Success(
            new GameActionResult(
                State: result.Value,
                IsCompleted: false));
    }

}