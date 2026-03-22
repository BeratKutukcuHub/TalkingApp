using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using TalkingAppMvp.App.Shared.Infrastructure.Configuration;
using TalkingAppMvp.App.Shared.Infrastructure.Concrete;
using TalkingAppMvp.App.Shared.Application.Interfaces;

namespace TalkingAppMvp.App.Shared.Infrastructure
{
    public static class SharedInrastructureDependencyInjection
    {
        public static IServiceCollection AddSharedInfrastructure(this IServiceCollection services,
        IConfiguration configuration) 
        {
            services.AddSingleton(typeof(ILogSerilog<>), typeof(LogSerilog<>));
            services.AddScoped<ICurrentUser, CurrentUser>();

            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = configuration.GetSection("REDIS").Get<RedisConfiguration>()!.ConnectionString;
            });

            services.AddScoped<IRedisCache, RedisCache>();

            return services;
        }

        public static IHostBuilder UseSharedInfrastructure(this IHostBuilder builder, IConfiguration configuration)
        {
            var configLog = configuration.GetSection("LOG").Get<LogConfiguration>();
            var logPath = Path.Combine(configLog!.FilePath, "Logs");
            Directory.CreateDirectory(logPath);
            builder.UseSerilog((context, services, configuration) =>
            {
                configuration
                .ReadFrom.Configuration(context.Configuration)
                .ReadFrom.Services(services)
                .Enrich.FromLogContext()
                .Enrich.WithMachineName()
                .Enrich.WithThreadId()
                .Enrich.WithProcessId()
                .Enrich.WithEnvironmentName()
                .Enrich.WithCorrelationId()
                .MinimumLevel.Information()
                .Filter.With()
                .WriteTo.Console()
                .WriteTo.File(Path.Combine(logPath, configLog!.FileName),
                rollingInterval: RollingInterval.Day);
            });
            return builder;
        }
    }
}