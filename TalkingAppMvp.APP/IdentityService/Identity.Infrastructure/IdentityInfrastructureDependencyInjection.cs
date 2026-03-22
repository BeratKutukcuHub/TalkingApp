using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TalkingAppMvp.APP.Identity.Application.Configuration;
using TalkingAppMvp.APP.Identity.Application.Interfaces;
using TalkingAppMvp.APP.Identity.Infrastructure.Repositories;
using TalkingAppMvp.APP.Identity.Infrastructure.Services;

namespace TalkingAppMvp.APP.Identity.Infrastructure;

public static class IdentityInfrastructureDependencyInjection
{
    public static IServiceCollection AddIdentityInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtConfiguration>(configuration.GetSection("AUTH"));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IProfileRepository, ProfileRepository>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IGenerateJwt, GenerateJwt>();
        services.AddScoped<IUserQueryService, UserQueryService>();

        return services;
    }
}
