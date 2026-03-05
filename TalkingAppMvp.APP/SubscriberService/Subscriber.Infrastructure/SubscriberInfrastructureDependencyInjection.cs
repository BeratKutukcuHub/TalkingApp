using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Infrastructure;
using TalkingAppMvp.App.Shared.Infrastructure.Concrete;
using TalkingAppMvp.App.Shared.Infrastructure.Repositories;
using TalkingAppMvp.APP.Subscriber.Application.Interfaces;
using TalkingAppMvp.APP.Subscriber.Infrastructure.Persistence;
using TalkingAppMvp.APP.Subscriber.Infrastructure.Repositories;

namespace TalkingAppMvp.APP.Subscriber.Infrastructure;

public static class SubscriberInfrastructureDependencyInjection
{
    public static IServiceCollection AddSubscriberInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSharedInfrastructure<SubscriberDbContext>(configuration);

        services.AddScoped<IPlanRepository, PlanRepository>();
        services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();
        
        services.AddScoped<IUnitOfWork>(sp => new UnitOfWork<SubscriberDbContext>(sp.GetRequiredService<SubscriberDbContext>()));

        return services;
    }
}
