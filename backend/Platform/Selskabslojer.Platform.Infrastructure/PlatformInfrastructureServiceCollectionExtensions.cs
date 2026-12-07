using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Selskabslojer.Platform.Infrastructure.Persistence;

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

        return services;
    }
}
