using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Infrastructure;
using TalkingAppMvp.App.Shared.Infrastructure.Concrete;
using TalkingAppMvp.App.Shared.Infrastructure.Repositories;
using TalkingAppMvp.APP.Identity.Application.Configuration;
using TalkingAppMvp.APP.Identity.Application.Interfaces;
using TalkingAppMvp.APP.Identity.Infrastructure.Persistence;
using TalkingAppMvp.APP.Identity.Infrastructure.Repositories;
using TalkingAppMvp.APP.Identity.Infrastructure.Services;

namespace TalkingAppMvp.APP.Identity.Infrastructure;

public static class IdentityInfrastructureDependencyInjection
{
    public static IServiceCollection AddIdentityInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSharedInfrastructure<IdentityDbContext>(configuration);

        services.Configure<JwtConfiguration>(configuration.GetSection("AUTH"));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IProfileRepository, ProfileRepository>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IGenerateJwt, GenerateJwt>();
        
        services.AddScoped<IUnitOfWork>(sp => new UnitOfWork<IdentityDbContext>(sp.GetRequiredService<IdentityDbContext>()));

        return services;
    }
}

