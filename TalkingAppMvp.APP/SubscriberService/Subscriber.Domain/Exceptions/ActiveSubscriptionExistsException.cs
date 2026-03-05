using TalkingAppMvp.App.Shared.Domain.Exceptions;

namespace TalkingAppMvp.APP.Subscriber.Domain.Exceptions;

public class ActiveSubscriptionExistsException : BaseException
{
    public ActiveSubscriptionExistsException(string message, string source, string method)
        : base(message, new ResponseType<object>
        {
            StatusCode = 409,
            Code = "ACTIVE_SUBSCRIPTION_EXISTS"
        }, source, method)
    {
    }
}
