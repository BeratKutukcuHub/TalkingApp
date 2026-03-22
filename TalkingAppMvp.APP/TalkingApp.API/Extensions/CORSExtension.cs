using TalkingAppMvp.APP.TalkingApp.API.Configuration;

namespace TalkingAppMvp.APP.TalkingApp.API.Extensions;

public static class CORSExtension
{
    public static IServiceCollection AddCORSExtension(this IServiceCollection services, IConfiguration configuration)
    {
        var corsConfig = configuration.GetSection("CORS").Get<CORSConfiguration>();
        var origins = corsConfig?.Origins?.ToArray() ?? Array.Empty<string>();

        services.AddCors(setupAction =>
        {
            setupAction.AddPolicy("CorsPolicy", policy =>
            {
                if (origins.Length > 0)
                {
                    policy.WithOrigins(origins)
                        .AllowAnyMethod()
                        .AllowAnyHeader()
                        .AllowCredentials()
                        .WithExposedHeaders("Content-Disposition")
                        .SetIsOriginAllowedToAllowWildcardSubdomains();
                }
                else
                {
                    policy.AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader()
                        .WithExposedHeaders("Content-Disposition");
                }
            });
        });
        return services;
    }
}
