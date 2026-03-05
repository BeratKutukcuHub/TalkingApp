using TalkingAppMvp.App.Shared.Domain.Exceptions;

namespace TalkingAppMvp.APP.Subscriber.Domain.Exceptions;

public class SubscriptionNotFoundException : BaseException
{
    public SubscriptionNotFoundException(string message, string source, string method)
        : base(message, new ResponseType<object>
        {
            StatusCode = 404,
            Code = "SUBSCRIPTION_NOT_FOUND"
        }, source, method)
    {
    }
}
