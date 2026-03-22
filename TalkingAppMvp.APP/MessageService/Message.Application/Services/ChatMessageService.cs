using TalkingAppMvp.APP.Message.Application.Interfaces;
using TalkingAppMvp.APP.Message.Domain.Entities;
using TalkingAppMvp.APP.Message.Domain.Exceptions;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Providers;
using TalkingAppMvp.App.Shared.Application.Services;
using MediatR;
using TalkingAppMvp.App.Shared.Application.Enums;
using TalkingAppMvp.App.Shared.Application.Events.Message;
using TalkingAppMvp.App.Shared.Application.Events.Subscriber;
using TalkingAppMvp.App.Shared.Domain.Exceptions;

namespace TalkingAppMvp.APP.Message.Application.Services;

public class ChatMessageService : GenericService<ChatMessage>, IChatMessageService
{
    private readonly IChatMessageRepository _repository;
    private readonly IRoomRepository _roomRepository;
    private readonly IRoomMemberRepository _roomMemberRepository;
    private readonly ISubscriptionQueryService _subscriptionQueryService;

    public ChatMessageService(
        IChatMessageRepository repository,
        IRoomRepository roomRepository,
        IRoomMemberRepository roomMemberRepository,
        ISubscriptionQueryService subscriptionQueryService,
        IServiceContext context,
        ILogSerilog<ChatMessage> logger)
        : base(repository, context, logger)
    {
        _repository = repository;
        _roomRepository = roomRepository;
        _roomMemberRepository = roomMemberRepository;
        _subscriptionQueryService = subscriptionQueryService;
    }

    public async Task<ChatMessage> SendMessageAsync(Guid roomId, Guid senderId, string content, Guid? replyToMessageId, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(ChatMessageService), nameof(SendMessageAsync));
        Logger.Information($"Sending message to room: {roomId} by user: {senderId}", logSource);

        var usage = await _subscriptionQueryService
            .GetUserSubscriptionUsageAsync(Context.CurrentUser.Id, cancellationToken);

        if (usage == null)
        {
            throw new UsageLimitExceededException(
                "Subscription not found",
                nameof(ChatMessageService),
                nameof(SendMessageAsync));
        }

        if (usage.CurrentMessageUsage >= usage.MaxMessages)
        {
            throw new UsageLimitExceededException(
                $"Message limit exceeded. Current: {usage.CurrentMessageUsage}, Max: {usage.MaxMessages}",
                nameof(ChatMessageService),
                nameof(SendMessageAsync));
        }

        await Context.UnitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var room = await _roomRepository.GetByIdAsync(roomId, cancellationToken);
            if (room == null)
                throw new RoomNotFoundException(roomId, nameof(ChatMessageService), nameof(SendMessageAsync));

            var member = await _roomMemberRepository.GetMemberAsync(roomId, senderId, cancellationToken);
            if (member == null || !member.IsActive)
                throw new UnauthorizedRoomAccessException("User is not a member of this room", nameof(ChatMessageService), nameof(SendMessageAsync));

            var message = ChatMessage.Create(roomId, senderId, content, replyToMessageId);
            
            var sequenceNumber = await _repository.GetNextSequenceNumberAsync(roomId, cancellationToken);
            message.SetSequenceNumber(sequenceNumber);
            
            await _repository.AddAsync(message, cancellationToken);

            room.UpdateLastMessageTime();
            await _roomRepository.UpdateAsync(room, cancellationToken);

            await Context.UnitOfWork.CommitTransactionAsync(cancellationToken);

            Logger.Information($"Successfully sent message: {message.Id}", logSource);

            // Event publishing after transaction commit
            await PublishMessageSentEventsAsync(message, senderId, roomId, cancellationToken);

            return message;
        }
        catch (Exception ex)
        {
            await Context.UnitOfWork.RollbackTransactionAsync(cancellationToken);
            Logger.Error($"Error sending message: {ex.Message}", ex, logSource);
            throw;
        }
    }

    public async Task<ChatMessage> SendMessageAsync(ChatMessage message, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(ChatMessageService), nameof(SendMessageAsync));
        Logger.Information($"Sending message to room: {message.RoomId} by user: {message.SenderId}", logSource);

        var usage = await _subscriptionQueryService
            .GetUserSubscriptionUsageAsync(Context.CurrentUser.Id, cancellationToken);

        if (usage == null)
        {
            throw new UsageLimitExceededException(
                "Subscription not found",
                nameof(ChatMessageService),
                nameof(SendMessageAsync));
        }

        if (usage.CurrentMessageUsage >= usage.MaxMessages)
        {
            throw new UsageLimitExceededException(
                $"Message limit exceeded. Current: {usage.CurrentMessageUsage}, Max: {usage.MaxMessages}",
                nameof(ChatMessageService),
                nameof(SendMessageAsync));
        }

        await Context.UnitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var room = await _roomRepository.GetByIdAsync(message.RoomId, cancellationToken);
            if (room == null)
                throw new RoomNotFoundException(message.RoomId, nameof(ChatMessageService), nameof(SendMessageAsync));

            var member = await _roomMemberRepository.GetMemberAsync(message.RoomId, message.SenderId, cancellationToken);
            if (member == null || !member.IsActive)
                throw new UnauthorizedRoomAccessException("User is not a member of this room", nameof(ChatMessageService), nameof(SendMessageAsync));

            // Set sequence number if not already set
            if (message.SequenceNumber == 0)
            {
                var sequenceNumber = await _repository.GetNextSequenceNumberAsync(message.RoomId, cancellationToken);
                message.SetSequenceNumber(sequenceNumber);
            }

            var createdMessage = await _repository.AddAsync(message, cancellationToken);

            room.UpdateLastMessageTime();
            await _roomRepository.UpdateAsync(room, cancellationToken);

            await Context.UnitOfWork.CommitTransactionAsync(cancellationToken);

            // Event publishing after transaction commit
            await PublishMessageSentEventsAsync(createdMessage, message.SenderId, message.RoomId, cancellationToken);

            Logger.Information($"Successfully sent message: {message.Id}", logSource);
            return createdMessage;
        }
        catch (Exception ex)
        {
            await Context.UnitOfWork.RollbackTransactionAsync(cancellationToken);
            Logger.Error($"Error sending message: {ex.Message}", ex, logSource);
            throw;
        }
    }

    public async Task<List<ChatMessage>> GetRoomMessagesAsync(Guid roomId, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(ChatMessageService), nameof(GetRoomMessagesAsync));
        Logger.Information($"Getting messages for room: {roomId}, page: {page}, pageSize: {pageSize}", logSource);

        var skip = (page - 1) * pageSize;
        return await _repository.GetRoomMessagesAsync(roomId, skip, pageSize, cancellationToken);
    }

    public async Task<int> GetRoomMessageCountAsync(Guid roomId, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(ChatMessageService), nameof(GetRoomMessageCountAsync));
        Logger.Information($"Getting message count for room: {roomId}", logSource);

        return await _repository.GetRoomMessageCountAsync(roomId, cancellationToken);
    }

    public async Task<int> GetUnreadCountAsync(Guid roomId, Guid userId, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(ChatMessageService), nameof(GetUnreadCountAsync));

        var member = await _roomMemberRepository.GetMemberAsync(roomId, userId, cancellationToken);
        if (member == null)
            return 0;

        // Use sequence-based unread count calculation
        var maxSequence = await _repository.GetMaxSequenceNumberAsync(roomId, cancellationToken);
        var unreadCount = Math.Max(0, maxSequence - member.LastReadSequenceNumber);
        
        return unreadCount;
    }

    public async Task<int> GetUnreadCountByTimestampAsync(Guid roomId, Guid userId, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(ChatMessageService), nameof(GetUnreadCountByTimestampAsync));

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
            var member = await _roomMemberRepository.GetMemberAsync(roomId, userId, cancellationToken);
            if (member != null)
            {
                // Get the latest sequence number in the room
                var maxSequence = await _repository.GetMaxSequenceNumberAsync(roomId, cancellationToken);
                
                // Update both timestamp and sequence number - EF handles transaction implicitly
                member.UpdateLastReadSequence(maxSequence);
                await _roomMemberRepository.UpdateAsync(member, cancellationToken);
            }

            Logger.Information($"Successfully marked messages as read up to sequence {member?.LastReadSequenceNumber}", logSource);
        }
        catch (Exception ex)
        {
            Logger.Error($"Error marking messages as read: {ex.Message}", ex, logSource);
            throw;
        }
    }

    public async Task<List<ChatMessage>> GetRoomMessagesBySequenceAsync(Guid roomId, int? fromSequenceNumber = null, int pageSize = 50, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(ChatMessageService), nameof(GetRoomMessagesBySequenceAsync));
        Logger.Information($"Getting messages for room: {roomId}, fromSequenceNumber: {fromSequenceNumber}, pageSize: {pageSize}", logSource);

        if (pageSize <= 0 || pageSize > 100)
            throw new InvalidMessageRangeException(0, pageSize, nameof(ChatMessageService), nameof(GetRoomMessagesBySequenceAsync));

        return await _repository.GetRoomMessagesBySequenceAsync(roomId, fromSequenceNumber, pageSize, cancellationToken);
    }

    public async Task<int> GetNextSequenceNumberAsync(Guid roomId, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(ChatMessageService), nameof(GetNextSequenceNumberAsync));
        Logger.Information($"Getting next sequence number for room: {roomId}", logSource);

        return await _repository.GetNextSequenceNumberAsync(roomId, cancellationToken);
    }

    public async Task<ChatMessage> SendMessageWithSequenceAsync(Guid roomId, Guid senderId, string content, Guid? replyToMessageId, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(ChatMessageService), nameof(SendMessageWithSequenceAsync));
        Logger.Information($"Sending message with sequence to room: {roomId} by user: {senderId}", logSource);

        return await SendMessageAsync(roomId, senderId, content, replyToMessageId, cancellationToken);
    }

    public async Task<ChatMessage> SendMessageDirectAsync(Guid roomId, Guid senderId, string content, Guid? replyToMessageId, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(ChatMessageService), nameof(SendMessageDirectAsync));
        Logger.Information($"Sending message directly to room: {roomId} by user: {senderId}", logSource);

        await Context.UnitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var room = await _roomRepository.GetByIdAsync(roomId, cancellationToken);
            if (room == null)
                throw new RoomNotFoundException(roomId, nameof(ChatMessageService), nameof(SendMessageDirectAsync));

            var member = await _roomMemberRepository.GetMemberAsync(roomId, senderId, cancellationToken);
            if (member == null || !member.IsActive)
                throw new UnauthorizedRoomAccessException("User is not a member of this room", nameof(ChatMessageService), nameof(SendMessageDirectAsync));

            var message = ChatMessage.Create(roomId, senderId, content, replyToMessageId);
            
            // Set sequence number
            var sequenceNumber = await _repository.GetNextSequenceNumberAsync(roomId, cancellationToken);
            message.SetSequenceNumber(sequenceNumber);
            
            await _repository.AddAsync(message, cancellationToken);

            room.UpdateLastMessageTime();
            await _roomRepository.UpdateAsync(room, cancellationToken);

            await Context.UnitOfWork.CommitTransactionAsync(cancellationToken);

            // Event publishing after transaction commit
            await PublishMessageSentEventsAsync(message, senderId, roomId, cancellationToken);

            Logger.Information($"Successfully sent message directly: {message.Id}", logSource);
            return message;
        }
        catch (Exception ex)
        {
            await Context.UnitOfWork.RollbackTransactionAsync(cancellationToken);
            Logger.Error($"Error sending message directly: {ex.Message}", ex, logSource);
            throw;
        }
    }

    public async Task<List<ChatMessage>> GetFlaggedMessagesAsync(CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(ChatMessageService), nameof(GetFlaggedMessagesAsync));
        Logger.Information("Getting flagged messages", logSource);

        return await _repository.GetFlaggedMessagesAsync(cancellationToken);
    }

    public async Task<MessageStatisticsResult> GetMessageStatisticsAsync(CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(ChatMessageService), nameof(GetMessageStatisticsAsync));
        Logger.Information("Getting message statistics", logSource);

        var totalMessages = await _repository.GetTotalMessageCountAsync(cancellationToken);
        var todayMessages = await _repository.GetTodayMessageCountAsync(cancellationToken);
        var activeRooms = await _roomRepository.GetActiveRoomCountAsync(cancellationToken);
        var flaggedMessages = await _repository.GetFlaggedMessageCountAsync(cancellationToken);
        var messagesByHour = await _repository.GetMessagesByHourAsync(cancellationToken);

        return new MessageStatisticsResult(
            totalMessages,
            todayMessages,
            activeRooms,
            flaggedMessages,
            messagesByHour
        );
    }

    private async Task PublishMessageSentEventsAsync(ChatMessage message, Guid senderId, Guid roomId, CancellationToken cancellationToken)
    {
        try
        {
            await Context.MessageBus.PublishAsync(new MessageSentAnalyticEvent(
                senderId,
                roomId,
                message.Id,
                DateTime.UtcNow
            ), cancellationToken);

            // notify subscriber module so usage counters increment
            try
            {
                await Context.MessageBus.PublishAsync(new MessageSentSubscriberEvent(
                    Context.CurrentUser.Id,
                    Context.CurrentUser.PlanId,
                    DateTime.UtcNow
                ), cancellationToken);
            }
            catch (Exception ex)
            {
                // log and swallow; subscriber update is eventual
                Logger.Error($"Failed to publish subscriber event: {ex.Message}", ex, new LogSource(nameof(ChatMessageService), nameof(PublishMessageSentEventsAsync)));
            }

            await Context.MessageBus.PublishAsync(new AuditLogEvent(
                ServiceType: "Message",
                EntityName: nameof(ChatMessage),
                EntityId: message.Id.ToString(),
                Action: "SEND",
                OldValues: null,
                NewValues: $"RoomId: {roomId}, SenderId: {senderId}",
                UserId: Context.CurrentUser.Id,
                IpAddress: Context.CurrentUser.IpAddress,
                UserAgent: Context.CurrentUser.UserAgent
            ), cancellationToken);
        }
        catch (Exception eventEx)
        {
            Logger.Error($"Event publishing failed: {eventEx.Message}", eventEx, new LogSource(nameof(ChatMessageService), nameof(PublishMessageSentEventsAsync)));
        }
    }
}