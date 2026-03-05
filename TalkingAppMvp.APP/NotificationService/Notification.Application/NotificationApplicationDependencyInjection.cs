using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace TalkingAppMvp.APP.Notification.Application;

public static class NotificationApplicationDependencyInjection
{
    public static IServiceCollection AddNotificationApplication(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));
        services.AddValidatorsFromAssembly(assembly);

        return services;
    }
}
