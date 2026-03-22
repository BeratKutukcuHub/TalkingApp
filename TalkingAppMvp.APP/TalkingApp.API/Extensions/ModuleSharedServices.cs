using Microsoft.Extensions.DependencyInjection;
using TalkingAppMvp.APP.TalkingApp.API.Concretes;
using MessageInterfaces = TalkingAppMvp.APP.Message.Application.Interfaces;
using PaymentInterfaces = TalkingAppMvp.APP.Payment.Application.Interfaces;
using SubscriberInterfaces = TalkingAppMvp.APP.Subscriber.Application.Interfaces;

namespace TalkingAppMvp.APP.TalkingApp.API.Extensions;

public static class ModuleSharedServices
{
    public static IServiceCollection AddModuleSharedServices(this IServiceCollection services)
    {
        services.AddScoped<MessageInterfaces.ISubscriptionQueryService, 
                          MessageServiceSubscriptionAdapter>();

        services.AddScoped<PaymentInterfaces.IOrderQueryService, 
                          PaymentServiceOrderAdapter>();

        services.AddScoped<MessageInterfaces.IUserQueryService, 
                          MessageServiceUserAdapter>();

        return services;
    }
}
