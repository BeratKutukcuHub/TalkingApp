using TalkingAppMvp.App.Shared.Domain.Exceptions;

namespace TalkingAppMvp.APP.Identity.Domain.Exceptions;

public class UserRoleNotFoundException : BaseException
{
    public UserRoleNotFoundException(string message, string source, string method) 
        : base(message, new ResponseType<object> 
        { 
            StatusCode = 404, 
            Code = "USER_ROLE_NOT_FOUND"
        }, source, method)
    {
    }
}
