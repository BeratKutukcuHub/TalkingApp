using TalkingAppMvp.APP.Message.Application.Interfaces;
using TalkingAppMvp.APP.Message.Domain.Entities;
using TalkingAppMvp.APP.Message.Domain.Exceptions;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Providers;
using TalkingAppMvp.App.Shared.Application.Services;
using MediatR;
using TalkingAppMvp.App.Shared.Application.Enums;
using TalkingAppMvp.APP.Subscriber.Application.Features.Subscription.Queries_Commands;
using TalkingAppMvp.App.Shared.Application.Events.Message;
using TalkingAppMvp.App.Shared.Application.Events.Subscriber;
using MassTransit;

namespace TalkingAppMvp.APP.Message.Application.Services;

public class ChatMessageService : GenericService<ChatMessage>, IChatMessageService
{
    private readonly IChatMessageRepository _repository;
    private readonly IRoomRepository _roomRepository;
    private readonly IRoomMemberRepository _roomMemberRepository;
    private readonly IMediator _mediator;
    private readonly IPublishEndpoint _publishEndpoint;

    public ChatMessageService(
        IChatMessageRepository repository,
        IRoomRepository roomRepository,
        IRoomMemberRepository roomMemberRepository,
        IServiceContext context,
        ILogSerilog<ChatMessage> logger,
        IMediator mediator,
        IPublishEndpoint publishEndpoint)
        : base(repository, context, logger)
    {
        _repository = repository;
        _roomRepository = roomRepository;
        _roomMemberRepository = roomMemberRepository;
        _mediator = mediator;
        _publishEndpoint = publishEndpoint;
    }

    public async Task<ChatMessage> SendMessageAsync(Guid roomId, Guid senderId, string content, Guid? replyToMessageId, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(ChatMessageService), nameof(SendMessageAsync));
        Logger.Information($"Sending message to room: {roomId} by user: {senderId}", logSource);

        try
        {
            var usageCheckCommand = new UpdateSubscriberUsageCommand(
                Context.CurrentUser.Id,
                Context.CurrentUser.PlanId,
                UsageType.MessageSent
            );

            var usageResult = await _mediator.Send(usageCheckCommand, cancellationToken);

            if (!usageResult.Success)
            {
                Logger.Warning($"Message limit exceeded for user: {senderId}. {usageResult.ErrorMessage}", logSource);
                throw new InvalidOperationException(usageResult.ErrorMessage ?? "Message limit exceeded");
            }

            await Context.UnitOfWork.BeginTransactionAsync(cancellationToken);

            var room = await _roomRepository.GetByIdAsync(roomId, cancellationToken);
            if (room == null)
                throw new RoomNotFoundException(roomId, nameof(ChatMessageService), nameof(SendMessageAsync));

            var member = await _roomMemberRepository.GetMemberAsync(roomId, senderId, cancellationToken);
            if (member == null || !member.IsActive)
                throw new UnauthorizedRoomAccessException("User is not a member of this room", nameof(ChatMessageService), nameof(SendMessageAsync));

            var message = ChatMessage.Create(roomId, senderId, content, replyToMessageId);
            await _repository.AddAsync(message, cancellationToken);

            room.UpdateLastMessageTime();
            await _roomRepository.UpdateAsync(room, cancellationToken);

            await Context.UnitOfWork.SaveChangesAsync(cancellationToken);
            await Context.UnitOfWork.CommitTransactionAsync(cancellationToken);

            await _publishEndpoint.Publish(new MessageSentEvent(
                Context.CurrentUser.Id,
                Context.CurrentUser.PlanId,
                DateTime.UtcNow,
                roomId,
                message.Id
            ), cancellationToken);

            await _publishEndpoint.Publish(new MessageSentAnalyticEvent(
                senderId,
                roomId,
                message.Id,
                DateTime.UtcNow
            ), cancellationToken);

            Logger.Information($"Successfully sent message: {message.Id}", logSource);
            return message;
        }
        catch (Exception ex)
        {
            await Context.UnitOfWork.RollbackTransactionAsync(cancellationToken);
            Logger.Error($"Error sending message: {ex.Message}", ex, logSource);
            throw;
        }
    }

    public async Task<List<ChatMessage>> GetRoomMessagesAsync(Guid roomId, int skip, int take, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(ChatMessageService), nameof(GetRoomMessagesAsync));
        Logger.Information($"Getting messages for room: {roomId}, skip: {skip}, take: {take}", logSource);

        return await _repository.GetRoomMessagesAsync(roomId, skip, take, cancellationToken);
    }

    public async Task<int> GetUnreadCountAsync(Guid roomId, Guid userId, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(ChatMessageService), nameof(GetUnreadCountAsync));

        var member = await _roomMemberRepository.GetMemberAsync(roomId, userId, cancellationToken);
        if (member == null || !member.LastReadAt.HasValue)
            return 0;

        return await _repository.GetUnreadCountAsync(roomId, member.LastReadAt.Value, cancellationToken);
    }

    public async Task MarkMessagesAsReadAsync(Guid roomId, Guid userId, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(ChatMessageService), nameof(MarkMessagesAsReadAsync));
        Logger.Information($"Marking messages as read for room: {roomId}, user: {userId}", logSource);

        try
        {
            await Context.UnitOfWork.BeginTransactionAsync(cancellationToken);

            var member = await _roomMemberRepository.GetMemberAsync(roomId, userId, cancellationToken);
            if (member != null)
            {
                member.UpdateLastRead();
                await _roomMemberRepository.UpdateAsync(member, cancellationToken);
                await Context.UnitOfWork.SaveChangesAsync(cancellationToken);
            }

            await Context.UnitOfWork.CommitTransactionAsync(cancellationToken);
            Logger.Information($"Successfully marked messages as read", logSource);
        }
        catch (Exception ex)
        {
            await Context.UnitOfWork.RollbackTransactionAsync(cancellationToken);
            Logger.Error($"Error marking messages as read: {ex.Message}", ex, logSource);
            throw;
        }
    }
}
