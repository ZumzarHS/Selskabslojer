using System.Text.Json;
using Selskabslojer.Platform.Application.Abstractions.Games;
using Selskabslojer.Platform.Application.Common.Results;

namespace Selskabslojer.Platform.Tests.Fakes;

public sealed class FakeGameModule(
    Result<JsonElement> initializationResult,
    Result<JsonElement>? gameViewResult = null) : IGameModule
{
    public string TemplateKey => "xor-y";

    public int InitializeCallCount { get; private set; }

    public int GetGameViewCallCount { get; private set; }

    public JsonElement ReceivedConfiguration { get; private set; }

    public JsonElement ReceivedState { get; private set; }

    public GamePlayer? ReceivedPlayer { get; private set; }

    public IReadOnlyCollection<GamePlayer> ReceivedPlayers { get; private set; }
        = [];

    public Result<JsonElement> Initialize(
        JsonElement configuration,
        IReadOnlyCollection<GamePlayer> players)
    {
        InitializeCallCount++;

        ReceivedConfiguration = configuration;
        ReceivedPlayers = players.ToList();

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
        ReceivedPlayers = players.ToList();

        return gameViewResult ?? Result<JsonElement>.Success(state);
    }
}