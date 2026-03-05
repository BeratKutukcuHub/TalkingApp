using TalkingAppMvp.App.Shared.Domain.Exceptions;

namespace TalkingAppMvp.APP.Identity.Domain.Exceptions;

public class DuplicateUserRoleException : BaseException
{
    public DuplicateUserRoleException(string message, string source, string method) 
        : base(message, new ResponseType<object> 
        { 
            StatusCode = 409, 
            Code = "DUPLICATE_USER_ROLE"
        }, source, method)
    {
    }
}
