using TalkingAppMvp.App.Shared.Domain.Exceptions;

namespace TalkingAppMvp.APP.Identity.Domain.Exceptions;

public class TokenGenerationException : BaseException
{
    public TokenGenerationException(string message, string source, string method) 
        : base(message, new ResponseType<object> 
        { 
            StatusCode = 500, 
            Code = "TOKEN_GENERATION_FAILED"
        }, source, method)
    {
    }
}
