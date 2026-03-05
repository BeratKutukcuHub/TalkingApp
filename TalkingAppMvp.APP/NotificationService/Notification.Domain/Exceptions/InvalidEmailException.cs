using TalkingAppMvp.App.Shared.Domain.Exceptions;

namespace TalkingAppMvp.APP.Notification.Domain.Exceptions;

public class InvalidEmailException : BaseException
{
    public InvalidEmailException(string className, string methodName)
        : base($"Invalid email address in {className}.{methodName}",
            new ResponseType<object>
            {
                StatusCode = 400,
                Code = "INVALID_EMAIL"
            }, className, methodName)
    {
    }
}
