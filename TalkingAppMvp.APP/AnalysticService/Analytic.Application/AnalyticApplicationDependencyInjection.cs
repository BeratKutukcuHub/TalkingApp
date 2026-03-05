using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using TalkingAppMvp.APP.Analytics.Application.Interfaces;
using TalkingAppMvp.APP.Analytics.Application.Services;

namespace TalkingAppMvp.APP.Analytics.Application;

public static class AnalyticsApplicationDependencyInjection
{
    public static IServiceCollection AddAnalyticsApplicationServices(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));

        services.AddValidatorsFromAssembly(assembly);

        services.AddScoped<IAnalyticsEventService, AnalyticsEventService>();

        return services;
    }
}
