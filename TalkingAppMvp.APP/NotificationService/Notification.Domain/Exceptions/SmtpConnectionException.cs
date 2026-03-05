using TalkingAppMvp.App.Shared.Domain.Exceptions;

namespace TalkingAppMvp.APP.Notification.Domain.Exceptions;

public class SmtpConnectionException : BaseException
{
    public SmtpConnectionException(string className, string methodName, string message)
        : base($"SMTP connection failed in {className}.{methodName}: {message}",
            new ResponseType<object>
            {
                StatusCode = 500,
                Code = "SMTP_CONNECTION_FAILED"
            }, className, methodName)
    {
    }
}
