using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TalkingAppMvp.APP.Analytics.Application.Interfaces;
using TalkingAppMvp.APP.Analytics.Infrastructure.Repositories;

namespace TalkingAppMvp.APP.Analytics.Infrastructure;

public static class AnalyticsInfrastructureDependencyInjection
{
    public static IServiceCollection AddAnalyticsInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IAuditLogRepository, AuditLogRepository>();

        return services;
    }
}
