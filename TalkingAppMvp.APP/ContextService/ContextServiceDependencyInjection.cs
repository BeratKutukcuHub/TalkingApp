using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TalkingAppMvp.APP.ContextService.Concrete;
using TalkingAppMvp.APP.ContextService.Persistence;
using TalkingAppMvp.App.Shared.Application.Interfaces;

namespace TalkingAppMvp.APP.ContextService;

public static class ContextServiceDependencyInjection
{
    public static IServiceCollection AddContextService(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetSection("MSSQL:ConnectionString").Value;

        services.AddDbContext<BaseDatabaseContext>(options =>
        {
            options.UseSqlServer(connectionString);
        });

        // Register only the Shared.Application IUnitOfWork interface
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
