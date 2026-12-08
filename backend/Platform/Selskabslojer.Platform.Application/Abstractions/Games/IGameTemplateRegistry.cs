using Selskabslojer.Platform.Contracts.Games;

namespace Selskabslojer.Platform.Application.Abstractions.Games;

public interface IGameTemplateRegistry
{
    GameTemplateDescriptor? GetByKey(string templateKey);
}