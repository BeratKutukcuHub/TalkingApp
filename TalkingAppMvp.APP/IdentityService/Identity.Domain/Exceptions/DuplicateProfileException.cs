using TalkingAppMvp.App.Shared.Domain.Exceptions;

namespace TalkingAppMvp.APP.Identity.Domain.Exceptions;

public class DuplicateProfileException : BaseException
{
    public DuplicateProfileException(string message, string source, string method) 
        : base(message, new ResponseType<object> 
        { 
            StatusCode = 409, 
            Code = "DUPLICATE_PROFILE"
        }, source, method)
    {
    }
}
