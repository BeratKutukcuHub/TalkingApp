using PaymentInterfaces = TalkingAppMvp.APP.Payment.Application.Interfaces;
using OrderInterfaces = TalkingAppMvp.APP.Order.Application.Interfaces;

namespace TalkingAppMvp.APP.TalkingApp.API.Concretes;

public class PaymentServiceOrderAdapter : PaymentInterfaces.IOrderQueryService
{
    private readonly OrderInterfaces.IOrderQueryService _orderQueryService;

    public PaymentServiceOrderAdapter(OrderInterfaces.IOrderQueryService orderQueryService)
    {
        _orderQueryService = orderQueryService;
    }

    public async Task<PaymentInterfaces.OrderDto?> GetOrderByConversationIdAsync(
        string conversationId, 
        CancellationToken cancellationToken)
    {
        var orderDto = await _orderQueryService.GetOrderByConversationIdAsync(conversationId, cancellationToken);
        
        if (orderDto == null) return null;

        return new PaymentInterfaces.OrderDto(
            orderDto.Id,
            orderDto.UserId,
            orderDto.PlanId,
            orderDto.PlanName,
            orderDto.Amount,
            orderDto.ConversationId,
            MapOrderStatus(orderDto.Status),
            orderDto.CreatedOrderAt
        );
    }

    public async Task UpdateOrderStatusWithoutSaveAsync(
        Guid orderId, 
        PaymentInterfaces.OrderStatusDto newStatus, 
        CancellationToken cancellationToken)
    {
        var orderStatus = MapOrderStatus(newStatus);
        await _orderQueryService.UpdateOrderStatusWithoutSaveAsync(orderId, orderStatus, cancellationToken);
    }

    private PaymentInterfaces.OrderStatusDto MapOrderStatus(OrderInterfaces.OrderStatusDto status)
    {
        return status switch
        {
            OrderInterfaces.OrderStatusDto.Pending => PaymentInterfaces.OrderStatusDto.Pending,
            OrderInterfaces.OrderStatusDto.Completed => PaymentInterfaces.OrderStatusDto.Completed,
            OrderInterfaces.OrderStatusDto.Failed => PaymentInterfaces.OrderStatusDto.Failed,
            OrderInterfaces.OrderStatusDto.Cancelled => PaymentInterfaces.OrderStatusDto.Cancelled,
            _ => throw new ArgumentException($"Unknown order status: {status}")
        };
    }

    private OrderInterfaces.OrderStatusDto MapOrderStatus(PaymentInterfaces.OrderStatusDto status)
    {
        return status switch
        {
            PaymentInterfaces.OrderStatusDto.Pending => OrderInterfaces.OrderStatusDto.Pending,
            PaymentInterfaces.OrderStatusDto.Completed => OrderInterfaces.OrderStatusDto.Completed,
            PaymentInterfaces.OrderStatusDto.Failed => OrderInterfaces.OrderStatusDto.Failed,
            PaymentInterfaces.OrderStatusDto.Cancelled => OrderInterfaces.OrderStatusDto.Cancelled,
            _ => throw new ArgumentException($"Unknown order status: {status}")
        };
    }
}
