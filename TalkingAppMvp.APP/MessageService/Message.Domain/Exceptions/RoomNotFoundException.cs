using TalkingAppMvp.App.Shared.Domain.Exceptions;

namespace TalkingAppMvp.APP.Message.Domain.Exceptions;

public class RoomNotFoundException : BaseException
{
    public RoomNotFoundException(Guid roomId, string className, string methodName)
        : base($"Room with ID '{roomId}' not found", new ResponseType<object>
        {
            StatusCode = 404,
            Code = "ROOM_NOT_FOUND"
        }, className, methodName)
    {
    }
}
