using Microsoft.Extensions.DependencyInjection;
using Selskabslojer.Platform.Application.Features.Sessions.CreateSession;
using Selskabslojer.Platform.Application.Features.Sessions.JoinSession;
using Selskabslojer.Platform.Application.Features.Sessions.GetSession;
using Selskabslojer.Platform.Application.Features.Sessions.StartSession;
using Selskabslojer.Platform.Application.Features.Sessions.GetGameState;

namespace Selskabslojer.Platform.Application;

public static class PlatformApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddPlatformApplication(
        this IServiceCollection services)
    {
        services.AddScoped<CreateSessionCommandHandler>();
        services.AddScoped<JoinSessionCommandHandler>();
        services.AddScoped<GetSessionQueryHandler>();
        services.AddScoped<StartSessionCommandHandler>();
        services.AddScoped<GetGameStateQueryHandler>();

        return services;
    }
}