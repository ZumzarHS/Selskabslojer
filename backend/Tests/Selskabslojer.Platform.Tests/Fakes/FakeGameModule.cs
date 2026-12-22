
using System.Text.Json;
using Selskabslojer.Platform.Application.Abstractions.Games;
using Selskabslojer.Platform.Application.Common.Results;

namespace Selskabslojer.Platform.Tests.Fakes;

public sealed class FakeGameModule(
    Result<JsonElement> initializationResult,
    Result<JsonElement>? gameViewResult = null,
    Result<GameActionResult>? actionResult = null,
    bool supportsHostParticipation = false,
    Func<JsonElement, bool, Result<JsonElement>>? sessionConfigurationFactory = null) : IGameModule
{
    public string TemplateKey => "xor-y";

    public bool SupportsHostParticipation => supportsHostParticipation;

    public bool? ReceivedHostParticipates { get; private set; }

    public Result<JsonElement> CreateSessionConfiguration(
        JsonElement gameConfiguration,
        bool hostParticipates)
    {
        ReceivedHostParticipates = hostParticipates;
        return sessionConfigurationFactory?.Invoke(gameConfiguration, hostParticipates)
            ?? Result<JsonElement>.Success(gameConfiguration.Clone());
    }

    public int InitializeCallCount { get; private set; }

    public int GetGameViewCallCount { get; private set; }

    public int ExecuteGameActionCallCount { get; private set; }

    public JsonElement ReceivedConfiguration { get; private set; }

    public JsonElement ReceivedState { get; private set; }

    public GamePlayer? ReceivedPlayer { get; private set; }

    public string? ReceivedAction { get; private set; }

    public JsonElement ReceivedPayload { get; private set; }

    public IReadOnlyCollection<GamePlayer> ReceivedPlayers { get; private set; }
        = [];

    public Result<JsonElement> Initialize(
        JsonElement configuration,
        IReadOnlyCollection<GamePlayer> players)
    {
        InitializeCallCount++;

        ReceivedConfiguration = configuration;
        ReceivedPlayers = [.. players];

        return initializationResult;
    }

    public Result<JsonElement> GetGameView(
        JsonElement configuration,
        JsonElement state,
        GamePlayer player,
        IReadOnlyCollection<GamePlayer> players)
    {
        GetGameViewCallCount++;

        ReceivedConfiguration = configuration;
        ReceivedState = state;
        ReceivedPlayer = player;
        ReceivedPlayers = [.. players];

        return gameViewResult ?? Result<JsonElement>.Success(state);
    }

    public Result<GameActionResult> ExecuteGameAction(
        JsonElement configuration,
        JsonElement state,
        GamePlayer player,
        IReadOnlyCollection<GamePlayer> players,
        string action,
        JsonElement payload)
    {
        ExecuteGameActionCallCount++;

        ReceivedConfiguration = configuration;
        ReceivedState = state;
        ReceivedPlayer = player;
        ReceivedPlayers = [.. players];
        ReceivedAction = action;
        ReceivedPayload = payload;

        return actionResult ?? Result<GameActionResult>.Success(
            new GameActionResult(
                State: state, 
                IsCompleted: false));
    }
}
