using TalkingAppMvp.APP.TalkingApp.API.Configuration;

namespace TalkingAppMvp.APP.TalkingApp.API.Extensions;

public static class CORSExtension
{
    public static IServiceCollection AddCORSExtension(this IServiceCollection services, IConfiguration configuration)
    {
        var corsConfig = configuration.GetSection("CORS").Get<CORSConfiguration>()!.Origins;
        services.AddCors(setupAction =>
        {
            setupAction.AddDefaultPolicy(policy =>
            {
                policy.WithOrigins(corsConfig)
                .AllowCredentials()
                .WithHeaders("Authorization", "Content-Type")
                .WithMethods("GET", "POST", "PUT", "DELETE");
            });
        });
        return services;
    }
}
