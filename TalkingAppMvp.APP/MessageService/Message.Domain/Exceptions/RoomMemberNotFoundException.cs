using TalkingAppMvp.App.Shared.Domain.Exceptions;

namespace TalkingAppMvp.APP.Message.Domain.Exceptions;

public class RoomMemberNotFoundException : BaseException
{
    public RoomMemberNotFoundException(Guid userId, string className, string methodName)
        : base($"Room member with user ID '{userId}' not found", new ResponseType<object>
        {
            StatusCode = 404,
            Code = "ROOM_MEMBER_NOT_FOUND"
        }, className, methodName)
    {
    }
}
