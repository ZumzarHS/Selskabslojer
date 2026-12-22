using System.Text.Json;
using Selskabslojer.Platform.Application.Common.Results;

namespace Selskabslojer.Platform.Application.Abstractions.Games;

public interface IGameModule
{
    string TemplateKey { get; }

    bool SupportsHostParticipation { get; }

    Result<JsonElement> CreateSessionConfiguration(
        JsonElement gameConfiguration,
        bool hostParticipates);

    Result<JsonElement> Initialize(
        JsonElement configuration,
        IReadOnlyCollection<GamePlayer> players);

    Result<JsonElement> GetGameView(
       JsonElement configuration,
       JsonElement state,
       GamePlayer player,
       IReadOnlyCollection<GamePlayer> players);

    Result<GameActionResult> ExecuteGameAction(
      JsonElement configuration,
      JsonElement state,
      GamePlayer player,
      IReadOnlyCollection<GamePlayer> players,
      string action,
      JsonElement payload);
}