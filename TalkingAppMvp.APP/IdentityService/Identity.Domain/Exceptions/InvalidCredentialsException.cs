using TalkingAppMvp.App.Shared.Domain.Exceptions;

namespace TalkingAppMvp.APP.Identity.Domain.Exceptions;

public class InvalidCredentialsException : BaseException
{
    public InvalidCredentialsException(string message, string source, string method) 
        : base(message, new ResponseType<object> 
        { 
            StatusCode = 401, 
            Code = "INVALID_CREDENTIALS"
        }, source, method)
    {
    }
}
