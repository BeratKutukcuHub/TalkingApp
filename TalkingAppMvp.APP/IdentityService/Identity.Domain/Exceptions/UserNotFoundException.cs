using TalkingAppMvp.App.Shared.Domain.Exceptions;

namespace TalkingAppMvp.APP.Identity.Domain.Exceptions;

public class UserNotFoundException : BaseException
{
    public UserNotFoundException(string message, string source, string method) 
        : base(message, new ResponseType<object> 
        { 
            StatusCode = 404, 
            Code = "USER_NOT_FOUND"
        }, source, method)
    {
    }
}
