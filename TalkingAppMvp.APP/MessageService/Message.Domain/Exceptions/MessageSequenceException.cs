using TalkingAppMvp.App.Shared.Domain.Exceptions;
using TalkingAppMvp.App.Shared.Domain;

namespace TalkingAppMvp.APP.Message.Domain.Exceptions;

public class MessageSequenceException : BaseException
{
    public MessageSequenceException(int fromSequence, int toSequence, string className, string methodName)
        : base($"Invalid message sequence range: {fromSequence} to {toSequence}", 
               new ResponseType<object> { StatusCode = 400, Code = "INVALID_SEQUENCE_RANGE" }, 
               className, methodName)
    {
    }

    public MessageSequenceException(string message, string className, string methodName)
        : base(message, 
               new ResponseType<object> { StatusCode = 400, Code = "MESSAGE_SEQUENCE_ERROR" }, 
               className, methodName)
    {
    }
}