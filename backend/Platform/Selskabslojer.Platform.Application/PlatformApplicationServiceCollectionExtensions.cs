using Microsoft.Extensions.DependencyInjection;
using Selskabslojer.Platform.Application.Features.Sessions.CreateSession;

namespace Selskabslojer.Platform.Application;

public static class PlatformApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddPlatformApplication(
        this IServiceCollection services)
    {
        services.AddScoped<CreateSessionCommandHandler>();

        return services;
    }
}