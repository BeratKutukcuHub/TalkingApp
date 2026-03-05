using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Domain;

namespace TalkingAppMvp.APP.TalkingApp.API.Middlewares;

public class HubAuthenticationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogSerilog<HubAuthenticationMiddleware> _logger;

    public HubAuthenticationMiddleware(RequestDelegate next, ILogSerilog<HubAuthenticationMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, ICurrentUser currentUser)
    {
        var logSource = new LogSource(nameof(HubAuthenticationMiddleware), nameof(InvokeAsync));

        if (context.Request.Path.StartsWithSegments("/messagehub"))
        {
            _logger.Information("Processing SignalR hub request for path {Path}", logSource, context.Request.Path);

            if (context.User.Identity?.IsAuthenticated != true)
            {
                _logger.Warning("Unauthenticated user attempting to access SignalR hub", logSource);
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Unauthorized: Authentication required");
                return;
            }

            if (currentUser.Id == Guid.Empty)
            {
                _logger.Warning("Authenticated user without valid UserId attempting to access SignalR hub", logSource);
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Unauthorized: Valid user ID required");
                return;
            }

            _logger.Information("User {UserId} authorized for SignalR hub access", logSource, currentUser.Id);
        }

        await _next(context);
    }
}