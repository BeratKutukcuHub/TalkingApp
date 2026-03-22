using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using TalkingAppMvp.APP.Order.Application.Interfaces;
using TalkingAppMvp.APP.Order.Application.Services;
using TalkingAppMvp.APP.Order.Application.Jobs;

namespace TalkingAppMvp.APP.Order.Application;

public static class OrderApplicationDependencyInjection
{
    public static IServiceCollection AddOrderApplicationServices(this IServiceCollection services)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<PendingOrderTimeoutJob>();
        
        return services;
    }
}
