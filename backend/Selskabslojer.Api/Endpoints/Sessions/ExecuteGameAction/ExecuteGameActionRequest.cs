using System.Text.Json;

namespace Selskabslojer.Api.Endpoints.Sessions.ExecuteGameAction;
public sealed record ExecuteGameActionRequest(
    string Action,
    JsonElement Payload);