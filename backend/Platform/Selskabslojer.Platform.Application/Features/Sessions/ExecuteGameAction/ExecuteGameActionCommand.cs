using System.Text.Json;

namespace Selskabslojer.Platform.Application.Features.Sessions.ExecuteGameAction;

public sealed record ExecuteGameActionCommand(
    string SessionCode,
    string AccessToken,
    string Action,
    JsonElement Payload);