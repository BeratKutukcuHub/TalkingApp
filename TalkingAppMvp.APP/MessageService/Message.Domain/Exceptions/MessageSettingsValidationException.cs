using TalkingAppMvp.App.Shared.Domain.Exceptions;
using TalkingAppMvp.App.Shared.Domain;

namespace TalkingAppMvp.APP.Message.Domain.Exceptions;

public class MessageSettingsValidationException : BaseException
{
    public MessageSettingsValidationException(string message, string className, string methodName)
        : base(message, 
               new ResponseType<object> { StatusCode = 400, Code = "MESSAGE_SETTINGS_VALIDATION_ERROR" }, 
               className, methodName)
    {
    }

    public MessageSettingsValidationException(string fieldName, string value, string className, string methodName)
        : base($"Invalid value for {fieldName}: {value}", 
               new ResponseType<object> { StatusCode = 400, Code = "INVALID_SETTINGS_VALUE" }, 
               className, methodName)
    {
    }
}