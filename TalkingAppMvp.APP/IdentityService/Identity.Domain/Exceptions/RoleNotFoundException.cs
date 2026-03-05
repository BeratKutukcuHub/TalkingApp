using TalkingAppMvp.App.Shared.Domain.Exceptions;

namespace TalkingAppMvp.APP.Identity.Domain.Exceptions;

public class RoleNotFoundException : BaseException
{
    public RoleNotFoundException(string message, string source, string method)
        : base(message, new ResponseType<object>
        {
            StatusCode = 404,
            Code = "ROLE_NOT_FOUND"
        }, source, method)
    {
    }
}

