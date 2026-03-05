namespace TalkingAppMvp.APP.TalkingApp.API.Middlewares;

public class CorrelationIdMiddleware
{
    private readonly RequestDelegate _next;

    public CorrelationIdMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        context.Items["CorrelationId"] = context.Request.Headers.TryGetValue("X-Correlation-Id", out var correlationId)
        ? correlationId.ToString()
        : Guid.NewGuid().ToString();

        await _next(context);

        if (!context.Response.HasStarted)
            context.Response.Headers["X-Correlation-Id"] = context.Items["CorrelationId"]?.ToString();

    }
}
