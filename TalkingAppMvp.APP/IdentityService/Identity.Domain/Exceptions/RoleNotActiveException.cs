using TalkingAppMvp.App.Shared.Domain.Exceptions;

namespace TalkingAppMvp.APP.Identity.Domain.Exceptions;

public class RoleNotActiveException : BaseException
{
    public RoleNotActiveException(string message, string source, string method) 
        : base(message, new ResponseType<object> 
        { 
            StatusCode = 400, 
            Code = "ROLE_NOT_ACTIVE"
        }, source, method)
    {
    }
}
