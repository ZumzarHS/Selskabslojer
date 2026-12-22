using System.Text.Json;
using Selskabslojer.Platform.Domain.Enums;

namespace Selskabslojer.Platform.Application.Features.Sessions.ExecuteGameAction;

public sealed record ExecuteGameActionResult(
    JsonElement GameView,
    GameSessionStatus SessionStatus);