using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using TalkingAppMvp.APP.Subscriber.Application.Interfaces;
using TalkingAppMvp.APP.Subscriber.Application.Services;
using TalkingAppMvp.APP.Subscriber.Application.Jobs;

namespace TalkingAppMvp.APP.Subscriber.Application;

public static class SubscriberApplicationDependencyInjection
{
    public static IServiceCollection AddSubscriberApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(SubscriberApplicationDependencyInjection).Assembly);

        services.AddScoped<ISubscriptionService, SubscriptionService>();
        services.AddScoped<ISubscriptionQueryService, SubscriptionQueryService>();
        services.AddScoped<IPlanService, PlanService>();
        services.AddScoped<IPlanQueryService, PlanQueryService>();
        services.AddScoped<MonthlyUsageResetJob>();

        return services;
    }
}


