using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using TalkingAppMvp.APP.Subscriber.Application.Interfaces;
using TalkingAppMvp.APP.Subscriber.Application.Services;

namespace TalkingAppMvp.APP.Subscriber.Application;

public static class SubscriberApplicationDependencyInjection
{
    public static IServiceCollection AddSubscriberApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(SubscriberApplicationDependencyInjection).Assembly);

        services.AddScoped<ISubscriptionService, SubscriptionService>();
        services.AddScoped<IPlanService, PlanService>();

        return services;
    }
}


