using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MassTransit;
using TalkingAppMvp.APP.Analytics.Application.Consumers;
using TalkingAppMvp.APP.Analytics.Application.Interfaces;
using TalkingAppMvp.APP.Analytics.Infrastructure.Persistence;
using TalkingAppMvp.APP.Analytics.Infrastructure.Repositories;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Infrastructure.Concrete;

namespace TalkingAppMvp.APP.Analytics.Infrastructure;

public static class AnalyticsInfrastructureDependencyInjection
{
    public static IServiceCollection AddAnalyticsInfrastructureServices(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AnalyticsDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IAnalyticsEventRepository, AnalyticsEventRepository>();
        services.AddScoped<IAuditLogRepository, AuditLogRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork<AnalyticsDbContext>>();

        return services;
    }
}
