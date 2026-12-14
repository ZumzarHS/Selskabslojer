using System.Text.Json;
using Selskabslojer.Platform.Application.Abstractions.Games;
using Selskabslojer.Platform.Application.Common.Results;

namespace Selskabslojer.Platform.Tests.Fakes;

public sealed class FakeGameModule(
    Result<JsonElement> initializationResult) : IGameModule
{
    public string TemplateKey => "xor-y";

    public int InitializeCallCount { get; private set; }

    public JsonElement ReceivedConfiguration { get; private set; }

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
}