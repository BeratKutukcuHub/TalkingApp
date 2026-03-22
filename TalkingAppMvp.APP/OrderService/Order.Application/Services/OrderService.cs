
using TalkingAppMvp.App.Shared.Application.Events;
using TalkingAppMvp.App.Shared.Application.Events.Message;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Services;
using TalkingAppMvp.App.Shared.Domain;
using TalkingAppMvp.APP.Order.Application.DTOs;
using TalkingAppMvp.APP.Order.Application.Features.Order.Queries_Commands;
using TalkingAppMvp.APP.Order.Application.Features.Order.Responses;
using TalkingAppMvp.APP.Order.Application.Interfaces;
using TalkingAppMvp.APP.Order.Domain.Exceptions;

namespace TalkingAppMvp.APP.Order.Application.Services;

public class OrderService : GenericService<Domain.Entities.Order>, IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IRedisCache _redisCache;
    private readonly IPaymentGatewayService _paymentGatewayService;
    

    public OrderService(
        IOrderRepository orderRepository,
        IServiceContext context,
        ILogSerilog<Domain.Entities.Order> logger,
        IRedisCache redisCache,
        IPaymentGatewayService paymentGatewayService) 
        : base(orderRepository, context, logger)
    {
        _orderRepository = orderRepository;
        _redisCache = redisCache;
        _paymentGatewayService = paymentGatewayService;
        
    }

    public async Task<List<Domain.Entities.Order>> GetUserOrdersAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await _orderRepository.GetUserOrdersAsync(userId, cancellationToken);
    }

    public async Task<CreateOrderResponse> CreateOrderAsync(CreateOrderCommand command, CancellationToken cancellationToken)
    {
        var userId = Context.CurrentUser.Id;
        if (userId == Guid.Empty)
        {
            Logger.Error("User ID not found in JWT token", new Exception("User ID not found"), new LogSource(nameof(OrderService), nameof(CreateOrderAsync)));
            throw new UnauthorizedAccessException("User ID not found in JWT token");
        }

        var userProfileCacheKey = $"profile:{userId}";
        var userProfile = await _redisCache.GetAsync<CachedUserProfile>(userProfileCacheKey, cancellationToken);

        if (userProfile == null)
        {
            Logger.Error("User profile not found in cache for user: {UserId}", new Exception("User profile not found"), new LogSource(nameof(OrderService), nameof(CreateOrderAsync)), userId);
            throw new InvalidOperationException($"User profile not found in cache for user: {userId}");
        }

        var conversationId = Context.CurrentUser.CorrelationId.ToString();
        
        var order = new Domain.Entities.Order(
            userId,
            command.PlanId,
            command.PlanName,
            command.PlanPrice,
            conversationId
        );

        await AddAsync(order, cancellationToken);

        var paymentResult = await _paymentGatewayService.InitializePaymentAsync(
            conversationId,
            command.PlanPrice,
            command.PlanName,
            command.PlanDescription,
            userProfile.Name,
            userProfile.Surname,
            userProfile.Email,
            userProfile.Address,
            userProfile.City,
            userProfile.Country,
            cancellationToken
        );

        if (!paymentResult.Success)
        {
            Logger.Error("Payment initialization failed: {ErrorMessage}", new Exception(paymentResult.ErrorMessage), new LogSource(nameof(OrderService), nameof(CreateOrderAsync)), paymentResult.ErrorMessage);
            throw new IyzicoApiException(paymentResult.ErrorMessage, nameof(OrderService), nameof(CreateOrderAsync));
        }

        order.SetPaymentUrl(paymentResult.PaymentUrl);
        await UpdateAsync(order, cancellationToken);

        Logger.Information("Order created successfully with payment URL - OrderId: {OrderId}", new LogSource(nameof(OrderService), nameof(CreateOrderAsync)), order.Id);

        // Event publishing after successful creation
        try
        {
            await Context.MessageBus.PublishAsync(new AuditLogEvent(
                ServiceType: "Order",
                EntityName: nameof(Domain.Entities.Order),
                EntityId: order.Id.ToString(),
                Action: "CREATE",
                OldValues: null,
                NewValues: $"Order created for Plan: {command.PlanName}, Amount: {command.PlanPrice}",
                UserId: Context.CurrentUser.Id,
                IpAddress: Context.CurrentUser.IpAddress,
                UserAgent: Context.CurrentUser.UserAgent
            ), cancellationToken);
        }
        catch (Exception eventEx)
        {
            Logger.Error($"Event publishing failed: {eventEx.Message}", eventEx, new LogSource(nameof(OrderService), nameof(CreateOrderAsync)));
        }

        return new CreateOrderResponse(
            order.Id,
            conversationId,
            paymentResult.PaymentUrl,
            command.PlanPrice,
            command.PlanName
        );
    }

    public async Task<GetOrderResponse> GetOrderByIdAsync(Guid orderId, CancellationToken cancellationToken)
    {
        var order = await GetByIdAsync(orderId, cancellationToken);
        if (order == null)
        {
            Logger.Error("Order not found: {OrderId}", new Exception("Order not found"), new LogSource(nameof(OrderService), nameof(GetOrderByIdAsync)), orderId);
            throw new OrderNotFoundException(orderId, nameof(OrderService), nameof(GetOrderByIdAsync));
        }

        var currentUserId = Context.CurrentUser.Id;
        if (order.UserId != currentUserId)
        {
            Logger.Warning("Unauthorized access attempt - UserId: {UserId}, OrderId: {OrderId}, OrderOwner: {OrderOwner}", new LogSource(nameof(OrderService), nameof(GetOrderByIdAsync)), currentUserId, orderId, order.UserId);
            throw new UnauthorizedAccessException("You are not authorized to view this order");
        }

        return new GetOrderResponse(
            order.Id,
            order.UserId,
            order.PlanId,
            order.PlanName,
            order.Amount,
            order.ConversationId,
            order.Status,
            order.IyzicoPaymentUrl,
            order.CreatedOrderAt,
            order.CompletedAt,
            order.FailedAt,
            order.CancelledAt
        );
    }

    public async Task UpdateOrderStatusAsync(Guid orderId, Domain.Enums.OrderStatus newStatus, CancellationToken cancellationToken)
    {
        var order = await GetByIdAsync(orderId, cancellationToken);
        if (order == null)
        {
            Logger.Error("Order not found: {OrderId}", new Exception("Order not found"), new LogSource(nameof(OrderService), nameof(UpdateOrderStatusAsync)), orderId);
            throw new OrderNotFoundException(orderId, nameof(OrderService), nameof(UpdateOrderStatusAsync));
        }

        try
        {
            order.UpdateStatus(newStatus);
            await UpdateAsync(order, cancellationToken);

            // Event publishing after successful update
            try
            {
                await Context.MessageBus.PublishAsync(new AuditLogEvent(
                    ServiceType: "Order",
                    EntityName: nameof(Domain.Entities.Order),
                    EntityId: order.Id.ToString(),
                    Action: "UpdateStatus",
                    OldValues: null,
                    NewValues: $"Status changed to {newStatus}",
                    UserId: Context.CurrentUser.Id,
                    IpAddress: Context.CurrentUser.IpAddress,
                    UserAgent: Context.CurrentUser.UserAgent
                ), cancellationToken);
            }
            catch (Exception eventEx)
            {
                Logger.Error($"Event publishing failed: {eventEx.Message}", eventEx, new LogSource(nameof(OrderService), nameof(UpdateOrderStatusAsync)));
            }
        }
        catch (InvalidOperationException ex)
        {
            Logger.Error("Invalid status transition - OrderId: {OrderId}, CurrentStatus: {CurrentStatus}, TargetStatus: {TargetStatus}", ex, new LogSource(nameof(OrderService), nameof(UpdateOrderStatusAsync)), orderId, order.Status, newStatus);
            throw new InvalidOrderStatusException(order.Status, newStatus, nameof(OrderService), nameof(UpdateOrderStatusAsync));
        }
    }

    public async Task<List<Domain.Entities.Order>> GetExpiredPendingOrdersAsync(DateTime timeoutThreshold, CancellationToken cancellationToken = default)
    {
        return await _orderRepository.GetExpiredPendingOrdersAsync(timeoutThreshold, cancellationToken);
    }
}

