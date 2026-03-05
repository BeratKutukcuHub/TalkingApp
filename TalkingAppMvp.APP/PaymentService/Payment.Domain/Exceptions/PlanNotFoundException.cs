using TalkingAppMvp.App.Shared.Domain;
using TalkingAppMvp.App.Shared.Domain.Exceptions;

namespace TalkingAppMvp.APP.Payment.Domain.Exceptions;

public class PlanNotFoundException : BaseException
{
    public PlanNotFoundException(Guid planId, string source, string method)
        : base($"Plan with ID {planId} not found.", new ResponseType<object>
        {
            StatusCode = 404,
            Code = "PLAN_NOT_FOUND"
        }, source, method)
    {
    }
}
