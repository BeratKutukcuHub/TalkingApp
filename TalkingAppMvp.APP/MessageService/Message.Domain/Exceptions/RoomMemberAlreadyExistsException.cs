using TalkingAppMvp.App.Shared.Domain.Exceptions;

namespace TalkingAppMvp.APP.Message.Domain.Exceptions;

public class RoomMemberAlreadyExistsException : BaseException
{
    public RoomMemberAlreadyExistsException(string className, string methodName)
        : base("User is already a member of this room", new ResponseType<object>
        {
            StatusCode = 409,
            Code = "ROOM_MEMBER_ALREADY_EXISTS"
        }, className, methodName)
    {
    }
}
