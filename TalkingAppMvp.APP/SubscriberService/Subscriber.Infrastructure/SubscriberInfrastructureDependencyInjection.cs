using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TalkingAppMvp.APP.Subscriber.Application.Interfaces;
using TalkingAppMvp.APP.Subscriber.Infrastructure.Repositories;

namespace TalkingAppMvp.APP.Subscriber.Infrastructure;

public static class SubscriberInfrastructureDependencyInjection
{
    public static IServiceCollection AddSubscriberInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IPlanRepository, PlanRepository>();
        services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();

        return services;
    }
}
