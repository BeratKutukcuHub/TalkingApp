using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Domain.Exceptions;

namespace TalkingAppMvp.APP.TalkingApp.API.Middlewares;

public class GlobalExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogSerilog<GlobalExceptionHandlerMiddleware> _logger;
    public GlobalExceptionHandlerMiddleware(RequestDelegate next,
    ILogSerilog<GlobalExceptionHandlerMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {

            if (context.Response.HasStarted)
            {
                _logger.Error(ex.Message, ex, new LogSource(nameof(GlobalExceptionHandlerMiddleware), nameof(InvokeAsync)),
                ex.StackTrace ?? string.Empty);
                return;
            }

            context.Response.ContentType = "application/json";
            if (ex is BaseException baseEx)
            {
                context.Response.StatusCode = (int)baseEx.Response.StatusCode;
                _logger.Error(baseEx.Message, baseEx, new LogSource(baseEx.Source, baseEx.Method), baseEx.StackTrace ?? string.Empty);
                await context.Response.WriteAsJsonAsync(new
                {
                    Code = baseEx.Response.Code,
                    Errors = baseEx.Response.Errors,
                    Data = string.Empty,
                    ResponseTime = DateTime.UtcNow
                });
                return;
            }
            if (ex is ValidationException validationEx)
            {
                context.Response.StatusCode = (int)validationEx.Response.StatusCode;
                _logger.Error(validationEx.Message, validationEx, new LogSource(validationEx.Source, validationEx.Method),
                validationEx.StackTrace ?? string.Empty);
                await context.Response.WriteAsJsonAsync(new
                {
                    Code = validationEx.Response.Code,
                    Errors = validationEx.Response.Errors,
                    Data = string.Empty,
                    ResponseTime = DateTime.UtcNow
                });
                return;
            }

            context.Response.StatusCode = 500;
            _logger.Error(ex.Message, ex, new LogSource(nameof(GlobalExceptionHandlerMiddleware),
            nameof(InvokeAsync)), ex.StackTrace ?? string.Empty);

            await context.Response.WriteAsJsonAsync(new
            {
                Code = "INTERNAL_SERVER_ERROR",
                Errors = ex.Message,
                Data = string.Empty,
                ResponseTime = DateTime.UtcNow
            });
            return;
        }
    }

}