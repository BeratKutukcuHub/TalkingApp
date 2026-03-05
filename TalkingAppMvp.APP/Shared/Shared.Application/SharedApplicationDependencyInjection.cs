using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using TalkingAppMvp.App.Shared.Application.Behaviors;
using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Services;

namespace TalkingAppMvp.App.Shared.Application;

public static class SharedApplicationDependencyInjection
{
    public static IServiceCollection AddSharedApplication(this IServiceCollection services, params Assembly[] assemblies)
    {
        var allAssemblies = new List<Assembly>
        {
            typeof(SharedApplicationDependencyInjection).Assembly,
            typeof(BaseHandler<,,>).Assembly
        };
        
        if (assemblies != null && assemblies.Length > 0)
        {
            allAssemblies.AddRange(assemblies);
        }
        
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssemblies(allAssemblies.ToArray());
            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
            cfg.AddOpenBehavior(typeof(CachingBehavior<,>));
        });

        services.AddScoped<IServiceContext, ServiceContext>();
        services.AddScoped<IHandlerContext, HandlerContext>();

        return services;
    }
}
