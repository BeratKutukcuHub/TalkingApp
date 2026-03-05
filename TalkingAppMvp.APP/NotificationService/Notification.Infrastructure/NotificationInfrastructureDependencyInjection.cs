using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Infrastructure;
using TalkingAppMvp.App.Shared.Infrastructure.Concrete;
using TalkingAppMvp.App.Shared.Infrastructure.Repositories;
using TalkingAppMvp.APP.Notification.Application.Interfaces;
using TalkingAppMvp.APP.Notification.Infrastructure.Configuration;
using TalkingAppMvp.APP.Notification.Infrastructure.Persistence;
using TalkingAppMvp.APP.Notification.Infrastructure.Repositories;
using TalkingAppMvp.APP.Notification.Infrastructure.Services;

namespace TalkingAppMvp.APP.Notification.Infrastructure;

public static class NotificationInfrastructureDependencyInjection
{
    public static IServiceCollection AddNotificationInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddSharedInfrastructure<NotificationDbContext>(configuration);
        
        services.Configure<SmtpSettings>(configuration.GetSection("SmtpSettings"));

        services.AddScoped<INotificationLogRepository, NotificationLogRepository>();
        services.AddScoped<IEmailService, SmtpEmailService>();
        services.AddSingleton<ITemplateEngine, ScribanTemplateEngine>();
        
        services.AddScoped<IUnitOfWork>(sp => new UnitOfWork<NotificationDbContext>(sp.GetRequiredService<NotificationDbContext>()));

        return services;
    }
}
