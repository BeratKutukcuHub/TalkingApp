using TalkingAppMvp.App.Shared.Domain.Exceptions;

namespace TalkingAppMvp.APP.Message.Domain.Exceptions;

public class ChatMessageNotFoundException : BaseException
{
    public ChatMessageNotFoundException(Guid messageId, string className, string methodName)
        : base($"Message with ID '{messageId}' not found", new ResponseType<object>
        {
            StatusCode = 404,
            Code = "CHAT_MESSAGE_NOT_FOUND"
        }, className, methodName)
    {
    }
}
