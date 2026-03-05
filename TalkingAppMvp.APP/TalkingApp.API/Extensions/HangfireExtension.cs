using Hangfire;
using Hangfire.SqlServer;
using TalkingAppMvp.APP.TalkingApp.API.Jobs;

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
        services.AddScoped<SalesReportJob>();

        return services;
    }

    public static IApplicationBuilder UseHangfireExtension(this IApplicationBuilder app, IConfiguration configuration)
    {
        var dashboardPath = configuration.GetValue<string>("Hangfire:DashboardPath") ?? "/hangfire";
        app.UseHangfireDashboard(dashboardPath);

        var cronExpression = configuration.GetValue<string>("Hangfire:SalesReport:CronExpression") ?? "0 0 1 * *";
        RecurringJob.AddOrUpdate<SalesReportJob>(
            "monthly-sales-report",
            job => job.GenerateMonthlySalesReportAsync(),
            cronExpression);

        return app;
    }
}