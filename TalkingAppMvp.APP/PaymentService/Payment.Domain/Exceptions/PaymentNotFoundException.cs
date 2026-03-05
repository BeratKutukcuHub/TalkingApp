using TalkingAppMvp.App.Shared.Domain;
using TalkingAppMvp.App.Shared.Domain.Exceptions;

namespace TalkingAppMvp.APP.Payment.Domain.Exceptions;

public class PaymentNotFoundException : BaseException
{
    public PaymentNotFoundException(Guid paymentId, string source, string method)
        : base($"Payment with ID {paymentId} not found.", new ResponseType<object>
        {
            StatusCode = 404,
            Code = "PAYMENT_NOT_FOUND"
        }, source, method)
    {
    }
}
