using TalkingAppMvp.App.Shared.Domain;
using TalkingAppMvp.App.Shared.Domain.Exceptions;

namespace TalkingAppMvp.APP.Payment.Domain.Exceptions;

public class DuplicatePaymentException : BaseException
{
    public DuplicatePaymentException(string conversationId, string source, string method)
        : base($"Payment with ConversationId {conversationId} already exists.", new ResponseType<object>
        {
            StatusCode = 409,
            Code = "DUPLICATE_PAYMENT"
        }, source, method)
    {
    }
}
