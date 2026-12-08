using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Selskabslojer.Platform.Application.Abstractions.Persistence;
using Selskabslojer.Platform.Application.Abstractions.Security;
using Selskabslojer.Platform.Application.Abstractions.Sessions;
using Selskabslojer.Platform.Infrastructure.Persistence;
using Selskabslojer.Platform.Infrastructure.Persistence.Repositories;
using Selskabslojer.Platform.Infrastructure.Security;
using Selskabslojer.Platform.Infrastructure.Sessions;

namespace Selskabslojer.Platform.Infrastructure;

public static class PlatformInfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddPlatformInfrastructure(
        this IServiceCollection services,
        string? connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<IGameRepository, GameRepository>();
        services.AddScoped<IGameSessionRepository, GameSessionRepository>();

        services.AddSingleton<ISessionCodeGenerator, SessionCodeGenerator>();
        services.AddSingleton<ISessionAccessTokenService, SessionAccessTokenService>();


        return services;
    }
}
