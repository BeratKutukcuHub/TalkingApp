using TalkingAppMvp.App.Shared.Domain.Exceptions;

namespace TalkingAppMvp.APP.Subscriber.Domain.Exceptions;

public class DuplicatePlanException : BaseException
{
    public DuplicatePlanException(string message, string source, string method)
        : base(message, new ResponseType<object>
        {
            StatusCode = 409,
            Code = "DUPLICATE_PLAN"
        }, source, method)
    {
    }
}
