using TalkingAppMvp.App.Shared.Domain;
using TalkingAppMvp.App.Shared.Domain.Exceptions;

namespace TalkingAppMvp.APP.Order.Domain.Exceptions;

public class OrderNotFoundException : BaseException
{
    public OrderNotFoundException(Guid orderId, string source, string method)
        : base($"Order with ID {orderId} not found.", new ResponseType<object>
        {
            StatusCode = 404,
            Code = "ORDER_NOT_FOUND"
        }, source, method)
    {
    }
}
