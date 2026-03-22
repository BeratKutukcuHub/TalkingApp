using TalkingAppMvp.App.Shared.Domain.Exceptions;
using TalkingAppMvp.App.Shared.Domain;

namespace TalkingAppMvp.APP.Message.Domain.Exceptions;

public class InvalidMessageRangeException : BaseException
{
    public InvalidMessageRangeException(string message, string className, string methodName)
        : base(message, 
               new ResponseType<object> { StatusCode = 400, Code = "INVALID_MESSAGE_RANGE" }, 
               className, methodName)
    {
    }

    public InvalidMessageRangeException(int fromSequence, int toSequence, string className, string methodName)
        : base($"Invalid message range: fromSequence ({fromSequence}) must be less than or equal to toSequence ({toSequence})", 
               new ResponseType<object> { StatusCode = 400, Code = "INVALID_SEQUENCE_RANGE" }, 
               className, methodName)
    {
    }
}