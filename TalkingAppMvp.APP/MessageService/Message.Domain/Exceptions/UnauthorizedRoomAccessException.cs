using TalkingAppMvp.App.Shared.Domain.Exceptions;

namespace TalkingAppMvp.APP.Message.Domain.Exceptions;

public class UnauthorizedRoomAccessException : BaseException
{
    public UnauthorizedRoomAccessException(string message, string className, string methodName)
        : base(message, new ResponseType<object>
        {
            StatusCode = 403,
            Code = "UNAUTHORIZED_ROOM_ACCESS"
        }, className, methodName)
    {
    }
}
