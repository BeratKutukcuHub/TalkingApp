using Hangfire;
using Hangfire.SqlServer;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Subscriber.Application.Jobs;
using TalkingAppMvp.APP.Order.Application.Jobs;

namespace TalkingAppMvp.APP.TalkingApp.API.Extensions;

public static class HangfireExtension
{
    public static IServiceCollection AddHangfireExtension(this IServiceCollection services, IConfiguration configuration)
    {
        var hangfireConnectionString = configuration.GetValue<string>("Hangfire:ConnectionString");

        services.AddHangfire(config => config
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UseSqlServerStorage(hangfireConnectionString, new SqlServerStorageOptions
            {
                CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
                SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
                QueuePollInterval = TimeSpan.Zero,
                UseRecommendedIsolationLevel = true,
                DisableGlobalLocks = true
            }));

        services.AddHangfireServer();

        return services;
    }

    public static IApplicationBuilder UseHangfireExtension(this IApplicationBuilder app, IConfiguration configuration)
    {
        var dashboardPath = configuration.GetValue<string>("Hangfire:DashboardPath") ?? "/hangfire";
        app.UseHangfireDashboard(dashboardPath);

        var recurringJobManager = app.ApplicationServices.GetRequiredService<IRecurringJobManager>();

        recurringJobManager.AddOrUpdate<MonthlyUsageResetJob>(
            "monthly-usage-reset",
            job => job.WorkAsync(),
            "0 0 1 * *");

        recurringJobManager.AddOrUpdate<PendingOrderTimeoutJob>(
            "pending-order-timeout",
            job => job.WorkAsync(),
            "*/5 * * * *");

        return app;
    }
}