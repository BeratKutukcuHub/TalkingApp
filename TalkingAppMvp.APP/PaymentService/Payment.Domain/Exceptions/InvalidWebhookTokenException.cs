using TalkingAppMvp.App.Shared.Domain;
using TalkingAppMvp.App.Shared.Domain.Exceptions;

namespace TalkingAppMvp.APP.Payment.Domain.Exceptions;

public class InvalidWebhookTokenException : BaseException
{
    public InvalidWebhookTokenException(string source, string method)
        : base("Invalid webhook token received from Iyzico.", new ResponseType<object>
        {
            StatusCode = 401,
            Code = "INVALID_WEBHOOK_TOKEN"
        }, source, method)
    {
    }
}
