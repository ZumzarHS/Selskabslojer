using Microsoft.Extensions.DependencyInjection;
using Selskabslojer.Platform.Application.Features.Sessions.CreateSession;
using Selskabslojer.Platform.Application.Features.Sessions.JoinSession;
using Selskabslojer.Platform.Application.Features.Sessions.GetSession;
using Selskabslojer.Platform.Application.Features.Sessions.StartSession;
using Selskabslojer.Platform.Application.Features.Sessions.GetGameState;
using Selskabslojer.Platform.Application.Features.Sessions.ExecuteGameAction;
using Selskabslojer.Platform.Application.Features.Games.GetGames;

namespace Selskabslojer.Platform.Application;

public static class PlatformApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddPlatformApplication(
        this IServiceCollection services)
    {
        // Games
        services.AddScoped<GetGamesQueryHandler>();

        // Sessions
        services.AddScoped<CreateSessionCommandHandler>();
        services.AddScoped<JoinSessionCommandHandler>();
        services.AddScoped<GetSessionQueryHandler>();
        services.AddScoped<StartSessionCommandHandler>();
        services.AddScoped<GetGameStateQueryHandler>();
        services.AddScoped<ExecuteGameActionCommandHandler>();

        return services;
    }
}