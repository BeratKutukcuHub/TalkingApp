using MassTransit;
using MediatR;
using TalkingAppMvp.App.Shared.Application.Events;
using TalkingAppMvp.App.Shared.Application.Events.Message;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Services;
using TalkingAppMvp.App.Shared.Domain;
using TalkingAppMvp.APP.Order.Application.Features.Order.Queries_Commands;
using TalkingAppMvp.APP.Payment.Application.Features.Payment.Queries_Commands;
using TalkingAppMvp.APP.Payment.Application.Features.Payment.Responses;
using TalkingAppMvp.APP.Payment.Application.Interfaces;
using TalkingAppMvp.APP.Payment.Domain.Exceptions;
using OrderStatus = TalkingAppMvp.APP.Order.Domain.Enums.OrderStatus;

namespace TalkingAppMvp.APP.Payment.Application.Services;

public class PaymentService : GenericService<Domain.Entities.Payment>, IPaymentService
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IWebhookValidator _webhookValidator;
    private readonly IMediator _mediator;
    private readonly Order.Application.Interfaces.IOrderRepository _orderRepository;
    private readonly IPublishEndpoint _publishEndpoint;

    public PaymentService(
        IPaymentRepository paymentRepository,
        IServiceContext context,
        ILogSerilog<Domain.Entities.Payment> logger,
        IWebhookValidator webhookValidator,
        IMediator mediator,
        Order.Application.Interfaces.IOrderRepository orderRepository,
        IPublishEndpoint publishEndpoint)
        : base(paymentRepository, context, logger)
    {
        _paymentRepository = paymentRepository;
        _webhookValidator = webhookValidator;
        _mediator = mediator;
        _orderRepository = orderRepository;
        _publishEndpoint = publishEndpoint;
    }

    public async Task<GetPaymentResponse> GetPaymentByOrderIdAsync(Guid orderId, CancellationToken cancellationToken)
    {
        Logger.Information("Retrieving payment for OrderId: {OrderId}", new LogSource(nameof(PaymentService), nameof(GetPaymentByOrderIdAsync)), orderId);

        var payment = await _paymentRepository.GetByOrderIdAsync(orderId, cancellationToken);
        if (payment == null)
        {
            Logger.Error("Payment not found for OrderId: {OrderId}", new Exception("Payment not found"), new LogSource(nameof(PaymentService), nameof(GetPaymentByOrderIdAsync)), orderId);
            throw new PaymentNotFoundException(orderId, nameof(PaymentService), nameof(GetPaymentByOrderIdAsync));
        }

        Logger.Information("Payment retrieved successfully - PaymentId: {PaymentId}", new LogSource(nameof(PaymentService), nameof(GetPaymentByOrderIdAsync)), payment.Id);

        return new GetPaymentResponse(
            payment.Id,
            payment.OrderId,
            payment.ConversationId,
            payment.IyzicoPaymentId ?? string.Empty,
            payment.Amount,
            payment.Status,
            payment.CreatedAt,
            payment.PaymentDate
        );
    }

    public async Task<GetPaymentResponse> GetPaymentByConversationIdAsync(string conversationId, CancellationToken cancellationToken)
    {
        Logger.Information("Retrieving payment for ConversationId: {ConversationId}", new LogSource(nameof(PaymentService), nameof(GetPaymentByConversationIdAsync)), conversationId);

        var payment = await _paymentRepository.GetByConversationIdAsync(conversationId, cancellationToken);
        if (payment == null)
        {
            Logger.Error("Payment not found for ConversationId: {ConversationId}", new Exception("Payment not found"), new LogSource(nameof(PaymentService), nameof(GetPaymentByConversationIdAsync)), conversationId);
            throw new PaymentNotFoundException(Guid.Empty, nameof(PaymentService), nameof(GetPaymentByConversationIdAsync));
        }

        Logger.Information("Payment retrieved successfully - PaymentId: {PaymentId}", new LogSource(nameof(PaymentService), nameof(GetPaymentByConversationIdAsync)), payment.Id);

        return new GetPaymentResponse(
            payment.Id,
            payment.OrderId,
            payment.ConversationId,
            payment.IyzicoPaymentId ?? string.Empty,
            payment.Amount,
            payment.Status,
            payment.CreatedAt,
            payment.PaymentDate
        );
    }


    public async Task<ProcessWebhookResponse> ProcessWebhookAsync(ProcessWebhookCommand command, CancellationToken cancellationToken)
    {
        Logger.Information("Processing webhook for ConversationId: {ConversationId}, Status: {Status}", new LogSource(nameof(PaymentService), nameof(ProcessWebhookAsync)), command.ConversationId, command.Status);

        var isValidToken = await _webhookValidator.ValidateWebhookTokenAsync(command.Token, cancellationToken);
        if (!isValidToken)
        {
            Logger.Error("Invalid webhook token received", new Exception("Invalid webhook token"), new LogSource(nameof(PaymentService), nameof(ProcessWebhookAsync)));
            throw new InvalidWebhookTokenException(nameof(PaymentService), nameof(ProcessWebhookAsync));
        }

        var existingPayment = await _paymentRepository.GetByConversationIdAsync(command.ConversationId, cancellationToken);
        if (existingPayment != null)
        {
            Logger.Warning("Duplicate webhook received for ConversationId: {ConversationId}, PaymentId: {PaymentId}", new LogSource(nameof(PaymentService), nameof(ProcessWebhookAsync)), command.ConversationId, existingPayment.Id);
            return new ProcessWebhookResponse(true, "Payment already processed (idempotent)", existingPayment.Id);
        }

        var order = await _orderRepository.GetByConversationIdAsync(command.ConversationId, cancellationToken);
        if (order == null)
        {
            Logger.Error("Order not found for ConversationId: {ConversationId}", new Exception("Order not found"), new LogSource(nameof(PaymentService), nameof(ProcessWebhookAsync)), command.ConversationId);
            throw new InvalidOperationException($"Order not found for ConversationId: {command.ConversationId}");
        }

        var payment = new Domain.Entities.Payment(
            order.Id,
            order.UserId,
            order.PlanId,
            command.PaidPrice,
            command.ConversationId
        );

        if (command.Status == "success")
        {
            payment.MarkAsSuccess(command.PaymentId, command.PaymentId, $"Status: {command.Status}, ConversationId: {command.ConversationId}");
            await AddAsync(payment, cancellationToken);

            Logger.Information("Payment successful - PaymentId: {PaymentId}, OrderId: {OrderId}", new LogSource(nameof(PaymentService), nameof(ProcessWebhookAsync)), payment.Id, order.Id);

            var updateOrderCommand = new UpdateOrderStatusCommand(order.Id, OrderStatus.Completed);
            await _mediator.Send(updateOrderCommand, cancellationToken);

            Logger.Information("Order status updated to Completed for OrderId: {OrderId}", new LogSource(nameof(PaymentService), nameof(ProcessWebhookAsync)), order.Id);
        }
        else
        {
            payment.MarkAsFailed($"Status: {command.Status}, ConversationId: {command.ConversationId}");
            await AddAsync(payment, cancellationToken);

            Logger.Information("Payment failed - PaymentId: {PaymentId}, OrderId: {OrderId}", new LogSource(nameof(PaymentService), nameof(ProcessWebhookAsync)), payment.Id, order.Id);

            var updateOrderCommand = new UpdateOrderStatusCommand(order.Id, OrderStatus.Failed);
            await _mediator.Send(updateOrderCommand, cancellationToken);
        }

        await _publishEndpoint.Publish(new AuditLogEvent(
            ServiceType: "Payment",
            EntityName: nameof(Domain.Entities.Payment),
            EntityId: payment.Id.ToString(),
            Action: "WebhookProcessed",
            OldValues: null,
            NewValues: null,
            UserId: Context.CurrentUser.Id,
            IpAddress: Context.CurrentUser.IpAddress,
            UserAgent: Context.CurrentUser.UserAgent
        ), cancellationToken);

        Logger.Information("Webhook processed successfully - ConversationId: {ConversationId}, PaymentId: {PaymentId}", new LogSource(nameof(PaymentService), nameof(ProcessWebhookAsync)), command.ConversationId, payment.Id);

        return new ProcessWebhookResponse(true, "Webhook processed successfully", payment.Id);
    }
}





