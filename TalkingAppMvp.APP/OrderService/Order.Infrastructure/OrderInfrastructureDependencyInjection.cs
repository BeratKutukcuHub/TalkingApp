using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TalkingAppMvp.APP.Order.Application.Interfaces;
using TalkingAppMvp.APP.Order.Infrastructure.Configuration;
using TalkingAppMvp.APP.Order.Infrastructure.Repositories;
using TalkingAppMvp.APP.Order.Infrastructure.Services;

namespace TalkingAppMvp.APP.Order.Infrastructure;

public static class OrderInfrastructureDependencyInjection
{
    public static IServiceCollection AddOrderInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IPaymentGatewayService, IyzicoPaymentGatewayService>();
        
        services.Configure<IyzicoSettings>(configuration.GetSection("Iyzico"));
        
        services.AddHttpClient<IPaymentGatewayService, IyzicoPaymentGatewayService>();
        
        return services;
    }
}
