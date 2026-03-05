using TalkingAppMvp.App.Shared.Domain.Exceptions;

namespace TalkingAppMvp.APP.Subscriber.Domain.Exceptions;

public class UsageLimitExceededException : BaseException
{
    public UsageLimitExceededException(string usageType, string className, string methodName)
        : base(
            $"{usageType} limit exceeded", 
            ResponseType<object>.Failure(
                new Dictionary<string, string> { { "error", $"{usageType} limit exceeded" } }, 
                400, 
                "UsageLimitExceeded"
            ), 
            className, 
            methodName)
    {
    }
}
