using TalkingAppMvp.App.Shared.Application;
using TalkingAppMvp.App.Shared.Infrastructure.Extension;
using TalkingAppMvp.App.Shared.Infrastructure.Configuration;
using TalkingAppMvp.App.Shared.Infrastructure;
using TalkingAppMvp.APP.ContextService;
using TalkingAppMvp.APP.Identity.Application;
using TalkingAppMvp.APP.Identity.Application.Configuration;
using TalkingAppMvp.APP.Identity.Infrastructure;
using TalkingAppMvp.APP.Subscriber.Application;
using TalkingAppMvp.APP.Subscriber.Infrastructure;
using TalkingAppMvp.APP.Order.Application;
using TalkingAppMvp.APP.Order.Infrastructure;
using TalkingAppMvp.APP.Payment.Application;
using TalkingAppMvp.APP.Payment.Infrastructure;
using TalkingAppMvp.APP.Order.Infrastructure.Configuration;
using TalkingAppMvp.APP.Order.Application.Interfaces;
using TalkingAppMvp.APP.Order.Infrastructure.Services;
using TalkingAppMvp.APP.Notification.Application;
using TalkingAppMvp.APP.Notification.Infrastructure;
using TalkingAppMvp.APP.Report.Application;
using TalkingAppMvp.APP.Report.Infrastructure;
using TalkingAppMvp.APP.Analytics.Application;
using TalkingAppMvp.APP.Analytics.Infrastructure;
using TalkingAppMvp.APP.Message.Application;
using TalkingAppMvp.APP.Message.Infrastructure;
using TalkingAppMvp.APP.Message.Application.Interfaces;
using TalkingAppMvp.APP.Identity.Application.Services;
using TalkingAppMvp.APP.Order.Application.Services;

namespace TalkingAppMvp.APP.TalkingApp.API.Extensions;

public static class ServiceRegistrationExtension
{
    public static IServiceCollection AddAllServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddContextService(configuration);

        services.AddSharedApplication(
            typeof(IdentityApplicationDependencyInjection).Assembly,
            typeof(SubscriberApplicationDependencyInjection).Assembly,
            typeof(OrderApplicationDependencyInjection).Assembly,
            typeof(PaymentApplicationDependencyInjection).Assembly,
            typeof(NotificationApplicationDependencyInjection).Assembly,
            typeof(ReportApplicationDependencyInjection).Assembly,
            typeof(AnalyticsApplicationDependencyInjection).Assembly,
            typeof(MessageApplicationDependencyInjection).Assembly
        );

        services.AddSharedInfrastructure(configuration);

        services.AddIdentityApplication(configuration);
        services.AddIdentityInfrastructure(configuration);

        services.AddSubscriberApplication();
        services.AddSubscriberInfrastructure(configuration);

        services.AddOrderApplicationServices();
        services.AddOrderInfrastructureServices(configuration);

        services.AddPaymentApplicationServices();
        services.AddPaymentInfrastructureServices(configuration);

        services.AddNotificationApplication();
        services.AddNotificationInfrastructure(configuration);

        services.AddReportApplication();
        services.AddReportInfrastructure(configuration);

        services.AddAnalyticsApplicationServices();
        services.AddAnalyticsInfrastructureServices(configuration);

        services.AddMessageApplicationServices();
        services.AddMessageInfrastructure(configuration);
        
        services.Configure<IyzicoSettings>(configuration.GetSection("Iyzico"));
        services.Configure<RefreshTokenConfiguration>(configuration.GetSection("Refresh"));
        services.AddHttpClient<IPaymentGatewayService, IyzicoPaymentGatewayService>();

        services.AddMassTransitWithRabbitMq(
            configuration,
            new[]
            {
                typeof(Analytics.Application.Consumers.AuditLogEventConsumer).Assembly,
                typeof(Notification.Application.Consumers.NotificationRequestedEventConsumer).Assembly,
                typeof(Report.Application.Consumers.SalesReportEventConsumer).Assembly
            }
        );

        services.AddScoped<IOrderQueryService, OrderQueryService>();

        return services;
    }
}
