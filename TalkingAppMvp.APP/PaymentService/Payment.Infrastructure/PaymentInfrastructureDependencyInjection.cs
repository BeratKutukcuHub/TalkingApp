using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Infrastructure;
using TalkingAppMvp.App.Shared.Infrastructure.Concrete;
using TalkingAppMvp.App.Shared.Infrastructure.Repositories;
using TalkingAppMvp.APP.Payment.Application.Interfaces;
using TalkingAppMvp.APP.Payment.Infrastructure.Configuration;
using TalkingAppMvp.APP.Payment.Infrastructure.Persistence;
using TalkingAppMvp.APP.Payment.Infrastructure.Repositories;
using TalkingAppMvp.APP.Payment.Infrastructure.Services;

namespace TalkingAppMvp.APP.Payment.Infrastructure;

public static class PaymentInfrastructureDependencyInjection
{
    public static IServiceCollection AddPaymentInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSharedInfrastructure<PaymentDbContext>(configuration);

        services.AddScoped<IPaymentRepository, PaymentRepository>();
        services.AddScoped<IWebhookValidator, IyzicoWebhookValidator>();
        
        services.AddScoped<IUnitOfWork>(sp => new UnitOfWork<PaymentDbContext>(sp.GetRequiredService<PaymentDbContext>()));
        
        services.Configure<IyzicoSettings>(configuration.GetSection("Iyzico"));
        
        return services;
    }
}
