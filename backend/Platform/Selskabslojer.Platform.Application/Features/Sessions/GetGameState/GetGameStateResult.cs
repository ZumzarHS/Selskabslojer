using System.Text.Json;
using Selskabslojer.Platform.Domain.Enums;

namespace Selskabslojer.Platform.Application.Features.Sessions.GetGameState;

public sealed record GetGameStateResult(
    JsonElement GameView,
    GameSessionStatus SessionStatus);
