using System.Text.Json;

namespace Selskabslojer.Platform.Application.Abstractions.Games;

public sealed record GameActionResult(
    JsonElement State,
    bool IsCompleted);