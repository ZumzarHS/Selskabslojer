using Selskabslojer.Platform.Application.Abstractions.Games;
using Selskabslojer.Platform.Contracts.Games;

namespace Selskabslojer.Api.Games;

public sealed class GameTemplateRegistry : IGameTemplateRegistry
{
    private readonly Dictionary<string, GameTemplateDescriptor> _templates = new();

    public GameTemplateRegistry()
    {
        Register(new GameTemplateDescriptor("xor-y", 1));
    }

    public GameTemplateDescriptor? GetByKey(string templateKey)
    {
        return _templates.GetValueOrDefault(templateKey);
    }

    private void Register(GameTemplateDescriptor template)
    {
        _templates.Add(template.TemplateKey, template);
    }
}