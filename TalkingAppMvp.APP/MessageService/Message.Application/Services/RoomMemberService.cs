using TalkingAppMvp.APP.Message.Application.Interfaces;
using TalkingAppMvp.APP.Message.Domain.Entities;
using TalkingAppMvp.APP.Message.Domain.Enums;
using TalkingAppMvp.APP.Message.Domain.Exceptions;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Providers;
using TalkingAppMvp.App.Shared.Application.Services;
using MediatR;
using TalkingAppMvp.App.Shared.Application.Enums;
using TalkingAppMvp.App.Shared.Application.Events.Subscriber;
using TalkingAppMvp.App.Shared.Application.Events.Message;
using TalkingAppMvp.App.Shared.Domain;
using TalkingAppMvp.App.Shared.Domain.Exceptions;


namespace TalkingAppMvp.APP.Message.Application.Services;

public class RoomMemberService : GenericService<RoomMember>, IRoomMemberService
{
    private readonly IRoomMemberRepository _repository;
    private readonly IRoomRepository _roomRepository;
    private readonly ISubscriptionQueryService _subscriptionQueryService;
    

    public RoomMemberService(
        IRoomMemberRepository repository,
        IRoomRepository roomRepository,
        ISubscriptionQueryService subscriptionQueryService,
        IServiceContext context,
        ILogSerilog<RoomMember> logger)
        : base(repository, context, logger)
    {
        _repository = repository;
        _roomRepository = roomRepository;
        _subscriptionQueryService = subscriptionQueryService;
        
    }

    public async Task<RoomMember> AddMemberAsync(Guid roomId, Guid userId, MemberRole role, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(RoomMemberService), nameof(AddMemberAsync));
        Logger.Information($"Adding member {userId} to room {roomId} with role {role}", logSource);

        try
        {
            var usage = await _subscriptionQueryService
                .GetUserSubscriptionUsageAsync(Context.CurrentUser.Id, cancellationToken);

            if (usage == null)
            {
                throw new UsageLimitExceededException(
                    "Subscription not found",
                    nameof(RoomMemberService),
                    nameof(AddMemberAsync));
            }

            if (usage.CurrentJoinToRoomUsage >= usage.MaxJoinToRoom)
            {
                throw new UsageLimitExceededException(
                    $"Room join limit exceeded. Current: {usage.CurrentJoinToRoomUsage}, Max: {usage.MaxJoinToRoom}",
                    nameof(RoomMemberService),
                    nameof(AddMemberAsync));
            }

            await Context.UnitOfWork.BeginTransactionAsync(cancellationToken);

            var room = await _roomRepository.GetByIdAsync(roomId, cancellationToken);
            if (room == null)
                throw new RoomNotFoundException(roomId, nameof(RoomMemberService), nameof(AddMemberAsync));

            var existingMember = await _repository.GetMemberAsync(roomId, userId, cancellationToken);
            if (existingMember != null && existingMember.IsActive)
                throw new RoomMemberAlreadyExistsException(nameof(RoomMemberService), nameof(AddMemberAsync));

            var member = RoomMember.Create(roomId, userId, role);
            await _repository.AddAsync(member, cancellationToken);

            room.IncrementMemberCount();
            await _roomRepository.UpdateAsync(room, cancellationToken);

            await Context.UnitOfWork.CommitTransactionAsync(cancellationToken);

            try
            {
                await Context.MessageBus.PublishAsync(new RoomJoinedEvent(
                    Context.CurrentUser.Id,
                    Context.CurrentUser.PlanId,
                    DateTime.UtcNow,
                    roomId
                ), cancellationToken);

                await Context.MessageBus.PublishAsync(new AuditLogEvent(
                    ServiceType: "Message",
                    EntityName: nameof(RoomMember),
                    EntityId: member.Id.ToString(),
                    Action: "JOIN",
                    OldValues: null,
                    NewValues: $"RoomId: {roomId}, UserId: {userId}, Role: {role}",
                    UserId: Context.CurrentUser.Id,
                    IpAddress: Context.CurrentUser.IpAddress,
                    UserAgent: Context.CurrentUser.UserAgent
                ), cancellationToken);
            }
            catch (Exception eventEx)
            {
                Logger.Error($"Event publishing failed: {eventEx.Message}", eventEx, logSource);
            }

            Logger.Information($"Successfully added member to room", logSource);
            return member;
        }
        catch (Exception ex)
        {
            await Context.UnitOfWork.RollbackTransactionAsync(cancellationToken);
            Logger.Error($"Error adding member: {ex.Message}", ex, logSource);
            throw;
        }
    }

    public async Task RemoveMemberAsync(Guid roomId, Guid userId, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(RoomMemberService), nameof(RemoveMemberAsync));
        Logger.Information($"Removing member {userId} from room {roomId}", logSource);

        try
        {
            await Context.UnitOfWork.BeginTransactionAsync(cancellationToken);

            var member = await _repository.GetMemberAsync(roomId, userId, cancellationToken);
            if (member == null)
                throw new RoomMemberNotFoundException(userId, nameof(RoomMemberService), nameof(RemoveMemberAsync));

            member.Leave();
            await _repository.UpdateAsync(member, cancellationToken);

            var room = await _roomRepository.GetByIdAsync(roomId, cancellationToken);
            if (room != null)
            {
                room.DecrementMemberCount();
                await _roomRepository.UpdateAsync(room, cancellationToken);
            }

            await Context.UnitOfWork.CommitTransactionAsync(cancellationToken);

            try
            {
                await Context.MessageBus.PublishAsync(new RoomMemberLeftEvent(
                    roomId,
                    userId,
                    DateTime.UtcNow
                ), cancellationToken);

                await Context.MessageBus.PublishAsync(new AuditLogEvent(
                    ServiceType: "Message",
                    EntityName: nameof(RoomMember),
                    EntityId: member.Id.ToString(),
                    Action: "LEAVE",
                    OldValues: null,
                    NewValues: $"RoomId: {roomId}, UserId: {userId}",
                    UserId: Context.CurrentUser.Id,
                    IpAddress: Context.CurrentUser.IpAddress,
                    UserAgent: Context.CurrentUser.UserAgent
                ), cancellationToken);
            }
            catch (Exception eventEx)
            {
                Logger.Error($"Event publishing failed: {eventEx.Message}", eventEx, logSource);
            }

            Logger.Information($"Successfully removed member from room", logSource);
        }
        catch (Exception ex)
        {
            await Context.UnitOfWork.RollbackTransactionAsync(cancellationToken);
            Logger.Error($"Error removing member: {ex.Message}", ex, logSource);
            throw;
        }
    }

    public async Task UpdateMemberRoleAsync(Guid roomId, Guid userId, MemberRole newRole, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(RoomMemberService), nameof(UpdateMemberRoleAsync));
        Logger.Information($"Updating member role for {userId} in room {roomId}", logSource);

        try
        {
            await Context.UnitOfWork.BeginTransactionAsync(cancellationToken);

            var member = await _repository.GetMemberAsync(roomId, userId, cancellationToken);
            if (member == null)
                throw new RoomMemberNotFoundException(userId, nameof(RoomMemberService), nameof(UpdateMemberRoleAsync));

            var oldRole = member.Role.ToString();
            
            member.UpdateRole(newRole);
            await _repository.UpdateAsync(member, cancellationToken);

            await Context.UnitOfWork.CommitTransactionAsync(cancellationToken);

            try
            {
                await Context.MessageBus.PublishAsync(new AuditLogEvent(
                    ServiceType: "Message",
                    EntityName: nameof(RoomMember),
                    EntityId: member.Id.ToString(),
                    Action: "UPDATE_ROLE",
                    OldValues: $"Role: {oldRole}",
                    NewValues: $"Role: {newRole}",
                    UserId: Context.CurrentUser.Id,
                    IpAddress: Context.CurrentUser.IpAddress,
                    UserAgent: Context.CurrentUser.UserAgent
                ), cancellationToken);
            }
            catch (Exception eventEx)
            {
                Logger.Error($"Event publishing failed: {eventEx.Message}", eventEx, logSource);
            }

            Logger.Information($"Successfully updated member role", logSource);
        }
        catch (Exception ex)
        {
            await Context.UnitOfWork.RollbackTransactionAsync(cancellationToken);
            Logger.Error($"Error updating member role: {ex.Message}", ex, logSource);
            throw;
        }
    }

    public async Task<List<RoomMember>> GetRoomMembersAsync(Guid roomId, CancellationToken cancellationToken = default)
    {
        return await _repository.GetRoomMembersAsync(roomId, cancellationToken);
    }

    public async Task<bool> IsMemberOfRoomAsync(Guid roomId, Guid userId, CancellationToken cancellationToken = default)
    {
        var member = await _repository.GetMemberAsync(roomId, userId, cancellationToken);
        return member != null && member.IsActive;
    }

    public async Task<bool> IsUserMemberOfRoomAsync(Guid userId, Guid roomId, CancellationToken cancellationToken = default)
    {
        var member = await _repository.GetMemberAsync(roomId, userId, cancellationToken);
        return member != null && member.IsActive;
    }

    public async Task<List<object>> GetUserRoomsWithDetailsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(RoomMemberService), nameof(GetUserRoomsWithDetailsAsync));
        Logger.Information($"Getting rooms for user: {userId}", logSource);

        return await _repository.GetUserRoomsWithDetailsAsync(userId, cancellationToken);
    }

    public async Task<List<object>> GetRoomUsersWithDetailsAsync(Guid roomId, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(RoomMemberService), nameof(GetRoomUsersWithDetailsAsync));
        Logger.Information($"Getting users for room: {roomId}", logSource);

        return await _repository.GetRoomUsersWithDetailsAsync(roomId, cancellationToken);
    }

    public async Task UpdateLastReadAsync(Guid roomId, Guid userId, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(RoomMemberService), nameof(UpdateLastReadAsync));

        try
        {
            await Context.UnitOfWork.BeginTransactionAsync(cancellationToken);

            var member = await _repository.GetMemberAsync(roomId, userId, cancellationToken);
            if (member != null)
            {
                member.UpdateLastRead();
                await _repository.UpdateAsync(member, cancellationToken);
            }

            await Context.UnitOfWork.CommitTransactionAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            await Context.UnitOfWork.RollbackTransactionAsync(cancellationToken);
            Logger.Error($"Error updating last read: {ex.Message}", ex, logSource);
            throw;
        }
    }

    public async Task UpdateLastReadSequenceAsync(Guid roomId, Guid userId, int lastReadSequenceNumber, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(RoomMemberService), nameof(UpdateLastReadSequenceAsync));
        Logger.Information($"Updating last read sequence for user {userId} in room {roomId} to sequence {lastReadSequenceNumber}", logSource);

        try
        {
            await Context.UnitOfWork.BeginTransactionAsync(cancellationToken);

            var member = await _repository.GetMemberAsync(roomId, userId, cancellationToken);
            if (member != null)
            {
                member.UpdateLastReadSequence(lastReadSequenceNumber);
                await _repository.UpdateAsync(member, cancellationToken);
            }

            await Context.UnitOfWork.CommitTransactionAsync(cancellationToken);
            Logger.Information($"Successfully updated last read sequence", logSource);
        }
        catch (Exception ex)
        {
            await Context.UnitOfWork.RollbackTransactionAsync(cancellationToken);
            Logger.Error($"Error updating last read sequence: {ex.Message}", ex, logSource);
            throw;
        }
    }

    public async Task<List<Room>> GetUserRoomsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(RoomMemberService), nameof(GetUserRoomsAsync));
        Logger.Information($"Getting rooms for user: {userId}", logSource);

        return await _repository.GetUserRoomsAsync(userId, cancellationToken);
    }

    public async Task RemoveUserFromRoomAsync(Guid roomId, Guid userId, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(RoomMemberService), nameof(RemoveUserFromRoomAsync));
        Logger.Information($"Admin removing user {userId} from room {roomId}", logSource);

        try
        {
            await Context.UnitOfWork.BeginTransactionAsync(cancellationToken);

            var member = await _repository.GetMemberAsync(roomId, userId, cancellationToken);
            if (member == null)
                throw new RoomMemberNotFoundException(userId, nameof(RoomMemberService), nameof(RemoveUserFromRoomAsync));

            member.Leave();
            await _repository.UpdateAsync(member, cancellationToken);

            var room = await _roomRepository.GetByIdAsync(roomId, cancellationToken);
            if (room != null)
            {
                room.DecrementMemberCount();
                await _roomRepository.UpdateAsync(room, cancellationToken);
            }

            await Context.UnitOfWork.CommitTransactionAsync(cancellationToken);

            try
            {
                await Context.MessageBus.PublishAsync(new AuditLogEvent(
                    ServiceType: "Message",
                    EntityName: nameof(RoomMember),
                    EntityId: member.Id.ToString(),
                    Action: "ADMIN_REMOVE",
                    OldValues: null,
                    NewValues: $"RoomId: {roomId}, UserId: {userId}",
                    UserId: Context.CurrentUser.Id,
                    IpAddress: Context.CurrentUser.IpAddress,
                    UserAgent: Context.CurrentUser.UserAgent
                ), cancellationToken);
            }
            catch (Exception eventEx)
            {
                Logger.Error($"Event publishing failed: {eventEx.Message}", eventEx, logSource);
            }

            Logger.Information($"Successfully removed user from room by admin", logSource);
        }
        catch (Exception ex)
        {
            await Context.UnitOfWork.RollbackTransactionAsync(cancellationToken);
            Logger.Error($"Error removing user from room: {ex.Message}", ex, logSource);
            throw;
        }
    }
}

