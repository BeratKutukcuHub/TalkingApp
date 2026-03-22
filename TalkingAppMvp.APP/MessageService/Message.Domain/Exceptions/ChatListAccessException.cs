using TalkingAppMvp.App.Shared.Domain.Exceptions;
using TalkingAppMvp.App.Shared.Domain;

namespace TalkingAppMvp.APP.Message.Domain.Exceptions;

public class ChatListAccessException : BaseException
{
    public ChatListAccessException(Guid userId, string className, string methodName)
        : base($"Cannot access chat list for user: {userId}", 
               new ResponseType<object> { StatusCode = 403, Code = "CHAT_LIST_ACCESS_DENIED" }, 
               className, methodName)
    {
    }

    public ChatListAccessException(string message, string className, string methodName)
        : base(message, 
               new ResponseType<object> { StatusCode = 403, Code = "CHAT_LIST_ACCESS_ERROR" }, 
               className, methodName)
    {
    }
}