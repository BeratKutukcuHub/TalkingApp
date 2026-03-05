using TalkingAppMvp.App.Shared.Domain.Exceptions;

namespace TalkingAppMvp.APP.Subscriber.Domain.Exceptions;

public class PlanNotActiveException : BaseException
{
    public PlanNotActiveException(string message, string source, string method)
        : base(message, new ResponseType<object>
        {
            StatusCode = 400,
            Code = "PLAN_NOT_ACTIVE"
        }, source, method)
    {
    }
}
