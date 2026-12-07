using System.Text.Json;

namespace Selskabslojer.Platform.Contracts.Games;

public sealed record GameSeedDefinition(
    Guid Id,
    string Title,
    string Description,
    string TemplateKey,
    JsonElement Configuration);
