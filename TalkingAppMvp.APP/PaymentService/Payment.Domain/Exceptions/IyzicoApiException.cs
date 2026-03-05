using TalkingAppMvp.App.Shared.Domain;
using TalkingAppMvp.App.Shared.Domain.Exceptions;

namespace TalkingAppMvp.APP.Payment.Domain.Exceptions;

public class IyzicoApiException : BaseException
{
    public IyzicoApiException(string message, string source, string method)
        : base($"Iyzico API error: {message}", new ResponseType<object>
        {
            StatusCode = 502,
            Code = "IYZICO_API_ERROR"
        }, source, method)
    {
    }
}
