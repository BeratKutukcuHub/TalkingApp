using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using TalkingAppMvp.APP.Payment.Application.Interfaces;
using TalkingAppMvp.APP.Payment.Application.Services;

namespace TalkingAppMvp.APP.Payment.Application;

public static class PaymentApplicationDependencyInjection
{
    public static IServiceCollection AddPaymentApplicationServices(this IServiceCollection services)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        
        services.AddScoped<IPaymentService, PaymentService>();
        
        return services;
    }
}



