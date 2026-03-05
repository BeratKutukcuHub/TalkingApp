using TalkingAppMvp.App.Shared.Domain.Exceptions;

namespace TalkingAppMvp.APP.Identity.Domain.Exceptions;

public class ProfileNotFoundException : BaseException
{
    public ProfileNotFoundException(string message, string source, string method)
        : base(message, new ResponseType<object>
        {
            StatusCode = 404,
            Code = "PROFILE_NOT_FOUND"
        }, source, method)
    {
    }
}

