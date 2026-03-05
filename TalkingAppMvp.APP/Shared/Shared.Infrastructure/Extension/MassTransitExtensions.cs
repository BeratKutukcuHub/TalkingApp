using System.Reflection;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Infrastructure.Concrete;
using TalkingAppMvp.App.Shared.Infrastructure.Configuration;

namespace TalkingAppMvp.App.Shared.Infrastructure.Extension;

public static class MassTransitExtensions
{
    public static IServiceCollection AddMassTransitWithRabbitMq(
        this IServiceCollection services,
        IConfiguration configuration,
        Assembly[] consumerAssemblies,
        Action<IBusRegistrationConfigurator>? configureBus = null)
    {
        var rabbitMqConfig = configuration.GetSection("RabbitMq").Get<RabbitMqConfiguration>()
            ?? throw new InvalidOperationException("RabbitMq configuration is missing");

        services.AddMassTransit(x =>
        {
            if (consumerAssemblies != null && consumerAssemblies.Length > 0)
            {
                foreach (var assembly in consumerAssemblies)
                {
                    x.AddConsumers(assembly);
                }
            }

            configureBus?.Invoke(x);

            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.Host(rabbitMqConfig.Host, rabbitMqConfig.Port, rabbitMqConfig.VirtualHost, h =>
                {
                    h.Username(rabbitMqConfig.Username);
                    h.Password(rabbitMqConfig.Password);
                });
                cfg.UseMessageRetry(r => r.Interval(rabbitMqConfig.RetryCount, TimeSpan.FromSeconds(rabbitMqConfig.RetryInterval)));
                cfg.ConfigureEndpoints(context);
            });
        });

        services.AddScoped<IMessageBus, MessageBus>();

        return services;
    }

    public static IServiceCollection AddMassTransitWithRabbitMq(
        this IServiceCollection services,
        IConfiguration configuration,
        Assembly[] consumerAssemblies,
        Action<IBusRegistrationConfigurator>? configureBus,
        Action<IRabbitMqBusFactoryConfigurator, IBusRegistrationContext>? configureRabbitMq)
    {
        var rabbitMqConfig = configuration.GetSection("RabbitMq").Get<RabbitMqConfiguration>()
            ?? throw new InvalidOperationException("RabbitMq configuration is missing");

        services.AddMassTransit(x =>
        {
            x.AddConsumers(consumerAssemblies);

            configureBus?.Invoke(x);

            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.Host(rabbitMqConfig.Host, rabbitMqConfig.Port, rabbitMqConfig.VirtualHost, h =>
                {
                    h.Username(rabbitMqConfig.Username);
                    h.Password(rabbitMqConfig.Password);
                });

                cfg.UseMessageRetry(r => r.Interval(rabbitMqConfig.RetryCount, TimeSpan.FromSeconds(rabbitMqConfig.RetryInterval)));
                configureRabbitMq?.Invoke(cfg, context);

                cfg.ConfigureEndpoints(context);
            });
        });

        services.AddScoped<IMessageBus, MessageBus>();

        return services;
    }
}
