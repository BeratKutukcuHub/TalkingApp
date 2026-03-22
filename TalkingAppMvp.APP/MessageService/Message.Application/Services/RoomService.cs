using TalkingAppMvp.APP.Message.Application.Interfaces;
using TalkingAppMvp.APP.Message.Domain.Entities;
using TalkingAppMvp.APP.Message.Domain.Enums;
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

public class RoomService : GenericService<Room>, IRoomService
{
    private readonly IRoomRepository _repository;
    private readonly IRoomMemberRepository _roomMemberRepository;
    private readonly ISubscriptionQueryService _subscriptionQueryService;
    

    public RoomService(
        IRoomRepository repository,
        IRoomMemberRepository roomMemberRepository,
        ISubscriptionQueryService subscriptionQueryService,
        IServiceContext context,
        ILogSerilog<Room> logger)
        : base(repository, context, logger)
    {
        _repository = repository;
        _roomMemberRepository = roomMemberRepository;
        _subscriptionQueryService = subscriptionQueryService;
        
    }

    public async Task<Room> CreateRoomAsync(string name, RoomType type, Guid createdBy, string? avatar = null, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(RoomService), nameof(CreateRoomAsync));
        Logger.Information($"Creating room: {name}, type: {type}, creator: {createdBy}", logSource);

        try
        {
            var usage = await _subscriptionQueryService
                .GetUserSubscriptionUsageAsync(Context.CurrentUser.Id, cancellationToken);

            if (usage == null)
            {
                throw new UsageLimitExceededException(
                    "Subscription not found",
                    nameof(RoomService),
                    nameof(CreateRoomAsync));
            }

            if (usage.CurrentRoomCreatedUsage >= usage.MaxRooms)
            {
                throw new UsageLimitExceededException(
                    $"Room creation limit exceeded. Current: {usage.CurrentRoomCreatedUsage}, Max: {usage.MaxRooms}",
                    nameof(RoomService),
                    nameof(CreateRoomAsync));
            }

            await Context.UnitOfWork.BeginTransactionAsync(cancellationToken);

            var room = Room.Create(name, type, createdBy, avatar);
            await _repository.AddAsync(room, cancellationToken);

            var creatorMember = RoomMember.Create(room.Id, createdBy, MemberRole.Owner);
            await _roomMemberRepository.AddAsync(creatorMember, cancellationToken);

            room.IncrementMemberCount();

            await Context.UnitOfWork.CommitTransactionAsync(cancellationToken);

            try
            {
                await Context.MessageBus.PublishAsync(new RoomCreatedEvent(
                    Context.CurrentUser.Id,
                    Context.CurrentUser.PlanId,
                    DateTime.UtcNow,
                    room.Id
                ), cancellationToken);

                await Context.MessageBus.PublishAsync(new RoomCreatedAnalyticEvent(
                    createdBy,
                    room.Id,
                    type.ToString(),
                    DateTime.UtcNow
                ), cancellationToken);

                await Context.MessageBus.PublishAsync(new AuditLogEvent(
                    ServiceType: "Message",
                    EntityName: nameof(Room),
                    EntityId: room.Id.ToString(),
                    Action: "CREATE",
                    OldValues: null,
                    NewValues: $"Name: {name}, Type: {type}, CreatedBy: {createdBy}",
                    UserId: Context.CurrentUser.Id,
                    IpAddress: Context.CurrentUser.IpAddress,
                    UserAgent: Context.CurrentUser.UserAgent
                ), cancellationToken);
            }
            catch (Exception eventEx)
            {
                Logger.Error($"Event publishing failed: {eventEx.Message}", eventEx, logSource);
            }

            Logger.Information($"Successfully created room: {room.Id}", logSource);
            return room;
        }
        catch (Exception ex)
        {
            await Context.UnitOfWork.RollbackTransactionAsync(cancellationToken);
            Logger.Error($"Error creating room: {ex.Message}", ex, logSource);
            throw;
        }
    }

    public async Task<Room> GetRoomByIdAsync(Guid roomId, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(RoomService), nameof(GetRoomByIdAsync));

        var room = await _repository.GetByIdAsync(roomId, cancellationToken);
        if (room == null)
        {
            Logger.Warning($"Room not found: {roomId}", logSource);
            throw new RoomNotFoundException(roomId, nameof(RoomService), nameof(GetRoomByIdAsync));
        }

        return room;
    }

    public async Task<List<Room>> GetUserRoomsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(RoomService), nameof(GetUserRoomsAsync));
        Logger.Information($"Getting rooms for user: {userId}", logSource);

        return await _repository.GetUserRoomsAsync(userId, cancellationToken);
    }

    public async Task UpdateRoomNameAsync(Guid roomId, string newName, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(RoomService), nameof(UpdateRoomNameAsync));
        Logger.Information($"Updating room name: {roomId}", logSource);

        try
        {
            await Context.UnitOfWork.BeginTransactionAsync(cancellationToken);

            var room = await GetRoomByIdAsync(roomId, cancellationToken);
            var oldName = room.Name;
            
            room.UpdateName(newName);

            await _repository.UpdateAsync(room, cancellationToken);

            await Context.UnitOfWork.CommitTransactionAsync(cancellationToken);

            try
            {
                await Context.MessageBus.PublishAsync(new AuditLogEvent(
                    ServiceType: "Message",
                    EntityName: nameof(Room),
                    EntityId: roomId.ToString(),
                    Action: "UPDATE_NAME",
                    OldValues: $"Name: {oldName}",
                    NewValues: $"Name: {newName}",
                    UserId: Context.CurrentUser.Id,
                    IpAddress: Context.CurrentUser.IpAddress,
                    UserAgent: Context.CurrentUser.UserAgent
                ), cancellationToken);
            }
            catch (Exception eventEx)
            {
                Logger.Error($"Event publishing failed: {eventEx.Message}", eventEx, logSource);
            }

            Logger.Information($"Successfully updated room name: {roomId}", logSource);
        }
        catch (Exception ex)
        {
            await Context.UnitOfWork.RollbackTransactionAsync(cancellationToken);
            Logger.Error($"Error updating room name: {ex.Message}", ex, logSource);
            throw;
        }
    }

    public async Task DeactivateRoomAsync(Guid roomId, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(RoomService), nameof(DeactivateRoomAsync));
        Logger.Information($"Deactivating room: {roomId}", logSource);

        try
        {
            await Context.UnitOfWork.BeginTransactionAsync(cancellationToken);

            var room = await GetRoomByIdAsync(roomId, cancellationToken);
            room.Deactivate();

            await _repository.UpdateAsync(room, cancellationToken);

            await Context.UnitOfWork.CommitTransactionAsync(cancellationToken);

            try
            {
                await Context.MessageBus.PublishAsync(new AuditLogEvent(
                    ServiceType: "Message",
                    EntityName: nameof(Room),
                    EntityId: roomId.ToString(),
                    Action: "DEACTIVATE",
                    OldValues: null,
                    NewValues: "IsActive: false",
                    UserId: Context.CurrentUser.Id,
                    IpAddress: Context.CurrentUser.IpAddress,
                    UserAgent: Context.CurrentUser.UserAgent
                ), cancellationToken);
            }
            catch (Exception eventEx)
            {
                Logger.Error($"Event publishing failed: {eventEx.Message}", eventEx, logSource);
            }

            Logger.Information($"Successfully deactivated room: {roomId}", logSource);
        }
        catch (Exception ex)
        {
            await Context.UnitOfWork.RollbackTransactionAsync(cancellationToken);
            Logger.Error($"Error deactivating room: {ex.Message}", ex, logSource);
            throw;
        }
    }

    public async Task<Room> CreateRoomDirectAsync(string name, RoomType type, Guid createdBy, string? avatar = null, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(RoomService), nameof(CreateRoomDirectAsync));
        Logger.Information($"Creating room directly: {name}, type: {type}, creator: {createdBy}", logSource);

        try
        {
            await Context.UnitOfWork.BeginTransactionAsync(cancellationToken);

            var room = Room.Create(name, type, createdBy, avatar);
            await _repository.AddAsync(room, cancellationToken);

            var creatorMember = RoomMember.Create(room.Id, createdBy, MemberRole.Owner);
            await _roomMemberRepository.AddAsync(creatorMember, cancellationToken);

            room.IncrementMemberCount();

            await Context.UnitOfWork.CommitTransactionAsync(cancellationToken);

            Logger.Information($"Successfully created room directly: {room.Id}", logSource);
            return room;
        }
        catch (Exception ex)
        {
            await Context.UnitOfWork.RollbackTransactionAsync(cancellationToken);
            Logger.Error($"Error creating room directly: {ex.Message}", ex, logSource);
            throw;
        }
    }

    public async Task<List<Room>> GetAllRoomsAsync(CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(RoomService), nameof(GetAllRoomsAsync));
        Logger.Information("Getting all rooms", logSource);

        return await _repository.GetAllAsync(cancellationToken);
    }

    public async Task ActivateRoomAsync(Guid roomId, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(RoomService), nameof(ActivateRoomAsync));
        Logger.Information($"Activating room: {roomId}", logSource);

        try
        {
            await Context.UnitOfWork.BeginTransactionAsync(cancellationToken);

            var room = await GetRoomByIdAsync(roomId, cancellationToken);
            room.Activate();

            await _repository.UpdateAsync(room, cancellationToken);

            await Context.UnitOfWork.CommitTransactionAsync(cancellationToken);

            try
            {
                await Context.MessageBus.PublishAsync(new AuditLogEvent(
                    ServiceType: "Message",
                    EntityName: nameof(Room),
                    EntityId: roomId.ToString(),
                    Action: "ACTIVATE",
                    OldValues: null,
                    NewValues: "IsActive: true",
                    UserId: Context.CurrentUser.Id,
                    IpAddress: Context.CurrentUser.IpAddress,
                    UserAgent: Context.CurrentUser.UserAgent
                ), cancellationToken);
            }
            catch (Exception eventEx)
            {
                Logger.Error($"Event publishing failed: {eventEx.Message}", eventEx, logSource);
            }

            Logger.Information($"Successfully activated room: {roomId}", logSource);
        }
        catch (Exception ex)
        {
            await Context.UnitOfWork.RollbackTransactionAsync(cancellationToken);
            Logger.Error($"Error activating room: {ex.Message}", ex, logSource);
            throw;
        }
    }

    public async Task<RoomStatisticsResult> GetRoomStatisticsAsync(CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(RoomService), nameof(GetRoomStatisticsAsync));
        Logger.Information("Getting room statistics", logSource);

        var totalRooms = await _repository.GetTotalRoomCountAsync(cancellationToken);
        var activeRooms = await _repository.GetActiveRoomCountAsync(cancellationToken);
        var privateRooms = await _repository.GetPrivateRoomCountAsync(cancellationToken);
        var publicRooms = totalRooms - privateRooms;
        var roomsByType = await _repository.GetRoomsByTypeAsync(cancellationToken);
        var totalMembers = await _roomMemberRepository.GetTotalMemberCountAsync(cancellationToken);
        var averageMessages = await _repository.GetAverageMessagesPerRoomAsync(cancellationToken);

        return new RoomStatisticsResult(
            totalRooms,
            activeRooms,
            privateRooms,
            publicRooms,
            roomsByType,
            totalMembers,
            averageMessages
        );
    }
}

