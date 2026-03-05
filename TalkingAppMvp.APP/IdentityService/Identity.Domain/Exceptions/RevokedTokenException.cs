using TalkingAppMvp.App.Shared.Domain.Exceptions;

namespace TalkingAppMvp.APP.Identity.Domain.Exceptions;

public class RevokedTokenException : BaseException
{
    public RevokedTokenException(string message, string source, string method) 
        : base(message, new ResponseType<object> 
        { 
            StatusCode = 401, 
            Code = "REVOKED_TOKEN"
        }, source, method)
    {
    }
}
