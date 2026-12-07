using System.Text.Json;
using Selskabslojer.Platform.Domain.Enums;

namespace Selskabslojer.Platform.Domain.Entities;

public class Game
{
    public Guid Id { get; private set; }

    public string Title { get; private set; }

    public string Description { get; private set; }

    public string TemplateKey { get; private set; }

    public JsonElement Configuration { get; private set; }

    public GameVisibility Visibility { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }
    private Game()
    {
        Title = string.Empty;
        Description = string.Empty;
        TemplateKey = string.Empty;
    }

    public Game(
        string title,
        string description,
        string templateKey,
        JsonElement configuration,
        GameVisibility visibility,
        DateTime createdAtUtc)
        : this(Guid.NewGuid(), title, description, templateKey, configuration, visibility, createdAtUtc)
    {
    }

    public Game(
        Guid id,
        string title,
        string description,
        string templateKey,
        JsonElement configuration,
        GameVisibility visibility,
        DateTime createdAtUtc)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Game ID cannot be empty.", nameof(id));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentNullException.ThrowIfNull(description);
        ArgumentException.ThrowIfNullOrWhiteSpace(templateKey);
        EnsureUtc(createdAtUtc, nameof(createdAtUtc));

        if (!Enum.IsDefined(visibility))
        {
            throw new ArgumentOutOfRangeException(nameof(visibility));
        }

        Id = id;
        Title = title;
        Description = description;
        TemplateKey = templateKey;
        Configuration = CloneObject(configuration, nameof(configuration));
        Visibility = visibility;
        CreatedAtUtc = createdAtUtc;
    }

    public void UpdateConfiguration(JsonElement configuration)
    {
        Configuration = CloneObject(configuration, nameof(configuration));
    }

    private static JsonElement CloneObject(JsonElement value, string parameterName)
    {
        if (value.ValueKind != JsonValueKind.Object)
        {
            throw new ArgumentException("Configuration must be a JSON object.", parameterName);
        }

        return value.Clone();
    }

    private static void EnsureUtc(DateTime value, string parameterName)
    {
        if (value.Kind != DateTimeKind.Utc)
        {
            throw new ArgumentException("Timestamp must be UTC.", parameterName);
        }
    }
}
