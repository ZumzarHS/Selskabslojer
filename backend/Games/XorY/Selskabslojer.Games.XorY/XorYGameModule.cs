using Selskabslojer.Games.XorY.Configuration;
using Selskabslojer.Games.XorY.State;
using Selskabslojer.Platform.Application.Abstractions.Games;
using Selskabslojer.Platform.Application.Common.Results;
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
        XorYConfiguration? gameConfiguration;

        try
        {
            gameConfiguration =
                configuration.Deserialize<XorYConfiguration>(SerializerOptions);
        }
        catch (JsonException)
        {
            return Result<JsonElement>.Failure(
                XorYGameErrors.InvalidConfiguration);
        }

        if (gameConfiguration is null)
            return Result<JsonElement>.Failure(
                XorYGameErrors.InvalidConfiguration);

        // 2. Validate Configuration
        var validationResult = ValidateConfiguration(gameConfiguration);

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

    private static Result ValidateConfiguration(
     XorYConfiguration configuration)
    {
        if (string.IsNullOrWhiteSpace(configuration.OptionX) ||
            string.IsNullOrWhiteSpace(configuration.OptionY))
        {
            return Result.Failure(XorYGameErrors.InvalidConfiguration);
        }

        if (configuration.OptionX == configuration.OptionY)
        {
            return Result.Failure(XorYGameErrors.InvalidConfiguration);
        }

        if (configuration.Questions is null ||
            configuration.Questions.Count == 0)
        {
            return Result.Failure(XorYGameErrors.InvalidConfiguration);
        }

        foreach (var question in configuration.Questions)
        {
            if (question is null ||
                string.IsNullOrWhiteSpace(question.Text) ||
                question.CorrectAnswer is not ("X" or "Y"))
            {
                return Result.Failure(XorYGameErrors.InvalidConfiguration);
            }
        }

        return Result.Success();
    }
}