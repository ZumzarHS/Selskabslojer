using Selskabslojer.Games.XorY.Actions;
using Selskabslojer.Games.XorY.Configuration;
using Selskabslojer.Games.XorY.State;
using Selskabslojer.Platform.Application.Common.Results;
using System.Text.Json;

namespace Selskabslojer.Games.XorY.Common
{
    public static class XorYGameSerializer
    {
        private static readonly JsonSerializerOptions SerializerOptions =
       new(JsonSerializerDefaults.Web);
        public static Result<XorYConfiguration> DeserializeConfiguration(JsonElement configuration)
        {
            XorYConfiguration? gameConfiguration;

            try
            {
                gameConfiguration =
                    configuration.Deserialize<XorYConfiguration>(SerializerOptions);
            }
            catch (JsonException)
            {
                return Result<XorYConfiguration>.Failure(XorYGameErrors.InvalidConfiguration);
            }

            if (gameConfiguration is null)
            {
                return Result<XorYConfiguration>.Failure(XorYGameErrors.InvalidConfiguration);
            }

            return Result<XorYConfiguration>.Success(gameConfiguration);
        }

        public static Result<GameState> DeserializeState(JsonElement state)
        {
            GameState? gameState;

            try
            {
                gameState = state.Deserialize<GameState>(SerializerOptions);
            }
            catch (JsonException)
            {
                return Result<GameState>.Failure(XorYGameErrors.InvalidState);
            }

            if (gameState is null)
                return Result<GameState>.Failure(XorYGameErrors.InvalidState);

            return Result<GameState>.Success(gameState);
        }

        public static Result<SubmitAnswerPayload> DeserializeSubmitAnswerPayload(
        JsonElement payload)
        {
            try
            {
                var result = payload.Deserialize<SubmitAnswerPayload>(
                    SerializerOptions);

                return result is null
                    ? Result<SubmitAnswerPayload>.Failure(XorYGameErrors.InvalidAction)
                    : Result<SubmitAnswerPayload>.Success(result);
            }
            catch (JsonException)
            {
                return Result<SubmitAnswerPayload>.Failure(
                    XorYGameErrors.InvalidAction);
            }
        }

        public static JsonElement Serialize<T>(T value)
        {
            return JsonSerializer.SerializeToElement(value, SerializerOptions);
        }
    }
}
