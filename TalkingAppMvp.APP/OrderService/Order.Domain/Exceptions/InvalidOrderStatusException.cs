using TalkingAppMvp.App.Shared.Domain;
using TalkingAppMvp.App.Shared.Domain.Exceptions;
using TalkingAppMvp.APP.Order.Domain.Enums;

namespace TalkingAppMvp.APP.Order.Domain.Exceptions;

public class InvalidOrderStatusException : BaseException
{
    public InvalidOrderStatusException(OrderStatus currentStatus, OrderStatus targetStatus, string source, string method)
        : base($"Cannot transition from {currentStatus} to {targetStatus}.", new ResponseType<object>
        {
            StatusCode = 400,
            Code = "INVALID_ORDER_STATUS_TRANSITION"
        }, source, method)
    {
    }
}
