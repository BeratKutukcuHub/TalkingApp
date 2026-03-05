using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Serilog.Context;
using TalkingAppMvp.App.Shared.Application.Interfaces;

namespace TalkingAppMvp.App.Shared.Infrastructure.Concrete
{
    public sealed class LogSerilog<TSource> : ILogSerilog<TSource>
    {
        private readonly ILogger<TSource> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public LogSerilog(ILogger<TSource> logger, IHttpContextAccessor httpContextAccessor)
        {
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
        }

        private string Message(string message) => message + " {@LogSource}";

        public void Debug(string message, LogSource logSource, params object[] args) =>
            PushProperty(() => _logger.LogDebug(Message(message), [.. args, logSource]), logSource);

        public void Error(string message, Exception ex, LogSource logSource, params object[] args) =>
            PushProperty(() => _logger.LogError(ex, Message(message), [.. args, logSource]), logSource);

        public void Information(string message, LogSource logSource, params object[] args) =>
            PushProperty(() => _logger.LogInformation(Message(message), [.. args, logSource]), logSource);

        public void Warning(string message, LogSource logSource, params object[] args) =>
            PushProperty(() => _logger.LogWarning(Message(message), [.. args, logSource]), logSource);

        private void PushProperty(Action log, LogSource logSource)
        {
            var httpContext = _httpContextAccessor.HttpContext;

            using (LogContext.PushProperty("CorrelationId", httpContext?.Items["CorrelationId"]))
            using (LogContext.PushProperty("IpAddress", httpContext?.Connection.RemoteIpAddress))
            using (LogContext.PushProperty("UserAgent", httpContext?.Request.Headers["User-Agent"].ToString()))
            using (LogContext.PushProperty("Source", logSource.Source))
            using (LogContext.PushProperty("Method", logSource.Method))
            {
                if (httpContext?.User.Identity?.IsAuthenticated == true)
                {
                    using (LogContext.PushProperty("UserId", httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value))
                    {
                        log();
                        return;
                    }
                }

                log();
            }
        }
    }
}