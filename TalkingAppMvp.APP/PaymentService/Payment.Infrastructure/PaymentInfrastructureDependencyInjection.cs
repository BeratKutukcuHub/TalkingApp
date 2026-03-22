using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TalkingAppMvp.APP.Payment.Application.Interfaces;
using TalkingAppMvp.APP.Payment.Infrastructure.Configuration;
using TalkingAppMvp.APP.Payment.Infrastructure.Repositories;
using TalkingAppMvp.APP.Payment.Infrastructure.Services;

namespace TalkingAppMvp.APP.Payment.Infrastructure;

public static class PaymentInfrastructureDependencyInjection
{
    public static IServiceCollection AddPaymentInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IPaymentRepository, PaymentRepository>();
        services.AddScoped<IWebhookValidator, IyzicoWebhookValidator>();
        
        services.Configure<IyzicoSettings>(configuration.GetSection("Iyzico"));
        
        return services;
    }
}
