using TalkingAppMvp.App.Shared.Application.Events.Message;
using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Utilities;
using TalkingAppMvp.App.Shared.Domain;
using TalkingAppMvp.APP.Payment.Application.Features.Payment.Queries_Commands;
using TalkingAppMvp.APP.Payment.Application.Features.Payment.Responses;
using TalkingAppMvp.APP.Payment.Application.Interfaces;
using TalkingAppMvp.APP.Payment.Domain.Exceptions;

namespace TalkingAppMvp.APP.Payment.Application.Features.Payment.Handlers;

public class ProcessWebhookCommandHandler : BaseHandler<ProcessWebhookCommand, ProcessWebhookResponse, ProcessWebhookCommandHandler>
{
    private readonly IOrderQueryService _orderQueryService;
    private readonly IWebhookValidator _webhookValidator;
    private readonly IPaymentRepository _paymentRepository;
    private readonly ILogSerilog<ProcessWebhookCommandHandler> _logger;

    public ProcessWebhookCommandHandler(
        IServiceContext context,
        IOrderQueryService orderQueryService,
        IWebhookValidator webhookValidator,
        IPaymentRepository paymentRepository,
        ILogSerilog<ProcessWebhookCommandHandler> logger)
        : base(context)
    {
        _orderQueryService = orderQueryService;
        _webhookValidator = webhookValidator;
        _paymentRepository = paymentRepository;
        _logger = logger;
    }

    public override async Task<ProcessWebhookResponse> Handle(ProcessWebhookCommand command, CancellationToken ct)
    {
        var isValidToken = await _webhookValidator.ValidateWebhookTokenAsync(command.Token, ct);
        if (!isValidToken)
        {
            throw new InvalidWebhookTokenException(nameof(ProcessWebhookCommandHandler), nameof(Handle));
        }

        var existingPayment = await _paymentRepository.GetByConversationIdAsync(command.ConversationId, ct);
        if (existingPayment != null)
        {
            return new ProcessWebhookResponse(true, "Payment already processed (idempotent)", existingPayment.Id);
        }

        var orderDto = await _orderQueryService.GetOrderByConversationIdAsync(command.ConversationId, ct);
        if (orderDto == null)
        {
            throw new InvalidOperationException($"Order not found for ConversationId: {command.ConversationId}");
        }

        await Context.UnitOfWork.BeginTransactionAsync(ct);

        try
        {
            var payment = new Domain.Entities.Payment(
                orderDto.Id,
                orderDto.UserId,
                orderDto.PlanId,
                command.PaidPrice,
                command.ConversationId
            );

            var oldStatus = "Pending";
            var newStatus = command.Status == "success" ? "Success" : "Failed";

            if (command.Status == "success")
            {
                payment.MarkAsSuccess(command.PaymentId, command.PaymentId, 
                    $"Status: {command.Status}, ConversationId: {command.ConversationId}");
                await _paymentRepository.AddAsync(payment, ct);
                await _orderQueryService.UpdateOrderStatusWithoutSaveAsync(orderDto.Id, OrderStatusDto.Completed, ct);
            }
            else
            {
                payment.MarkAsFailed($"Status: {command.Status}, ConversationId: {command.ConversationId}");
                await _paymentRepository.AddAsync(payment, ct);
                await _orderQueryService.UpdateOrderStatusWithoutSaveAsync(orderDto.Id, OrderStatusDto.Failed, ct);
            }

            await Context.UnitOfWork.CommitTransactionAsync(ct);

            // Event publishing after transaction commit
            try
            {
                await Context.MessageBus.PublishAsync(new AuditLogEvent(
                    ServiceType: "Payment",
                    EntityName: nameof(Domain.Entities.Payment),
                    EntityId: payment.Id.ToString(),
                    Action: "WebhookProcessed",
                    OldValues: $"Status: {oldStatus}, ConversationId: {command.ConversationId}",
                    NewValues: $"Status: {newStatus}, ConversationId: {command.ConversationId}",
                    UserId: Context.CurrentUser.Id,
                    IpAddress: Context.CurrentUser.IpAddress,
                    UserAgent: Context.CurrentUser.UserAgent
                ), ct);
            }
            catch (Exception eventEx)
            {
                // Log event publishing failure but don't fail the operation
                _logger.Error($"Event publishing failed: {eventEx.Message}", eventEx, new LogSource(nameof(ProcessWebhookCommandHandler), nameof(Handle)));
            }

            return new ProcessWebhookResponse(true, "Webhook processed successfully", payment.Id);
        }
        catch (Exception)
        {
            await Context.UnitOfWork.RollbackTransactionAsync(ct);
            throw;
        }
    }
}
