using TalkingAppMvp.App.Shared.Domain.Exceptions;

namespace TalkingAppMvp.APP.Subscriber.Domain.Exceptions;

public class PlanNotFoundException : BaseException
{
    public PlanNotFoundException(string message, string source, string method)
        : base(message, new ResponseType<object>
        {
            StatusCode = 404,
            Code = "PLAN_NOT_FOUND"
        }, source, method)
    {
    }
}
