using TalkingAppMvp.APP.Message.Application.Interfaces;
using TalkingAppMvp.APP.Message.Domain.Entities;
using TalkingAppMvp.APP.Message.Domain.Enums;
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

public class RoomService : GenericService<Room>, IRoomService
{
    private readonly IRoomRepository _repository;
    private readonly IRoomMemberRepository _roomMemberRepository;
    private readonly IMediator _mediator;
    private readonly IPublishEndpoint _publishEndpoint;

    public RoomService(
        IRoomRepository repository,
        IRoomMemberRepository roomMemberRepository,
        IServiceContext context,
        ILogSerilog<Room> logger,
        IMediator mediator,
        IPublishEndpoint publishEndpoint)
        : base(repository, context, logger)
    {
        _repository = repository;
        _roomMemberRepository = roomMemberRepository;
        _mediator = mediator;
        _publishEndpoint = publishEndpoint;
    }

    public async Task<Room> CreateRoomAsync(string name, RoomType type, Guid createdBy, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(RoomService), nameof(CreateRoomAsync));
        Logger.Information($"Creating room: {name}, type: {type}, creator: {createdBy}", logSource);

        try
        {
            var usageCheckCommand = new UpdateSubscriberUsageCommand(
                Context.CurrentUser.Id,
                Context.CurrentUser.PlanId,
                UsageType.RoomCreated
            );

            var usageResult = await _mediator.Send(usageCheckCommand, cancellationToken);

            if (!usageResult.Success)
            {
                Logger.Warning($"Room creation limit exceeded for user: {createdBy}. {usageResult.ErrorMessage}", logSource);
                throw new InvalidOperationException(usageResult.ErrorMessage ?? "Room creation limit exceeded");
            }

            await Context.UnitOfWork.BeginTransactionAsync(cancellationToken);

            var room = Room.Create(name, type, createdBy);
            await _repository.AddAsync(room, cancellationToken);

            var creatorMember = RoomMember.Create(room.Id, createdBy, MemberRole.Owner);
            await _roomMemberRepository.AddAsync(creatorMember, cancellationToken);

            room.IncrementMemberCount();

            await Context.UnitOfWork.SaveChangesAsync(cancellationToken);
            await Context.UnitOfWork.CommitTransactionAsync(cancellationToken);

            await _publishEndpoint.Publish(new RoomCreatedEvent(
                Context.CurrentUser.Id,
                Context.CurrentUser.PlanId,
                DateTime.UtcNow,
                room.Id
            ), cancellationToken);

            await _publishEndpoint.Publish(new RoomCreatedAnalyticEvent(
                createdBy,
                room.Id,
                type.ToString(),
                DateTime.UtcNow
            ), cancellationToken);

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
            room.UpdateName(newName);

            await _repository.UpdateAsync(room, cancellationToken);
            await Context.UnitOfWork.SaveChangesAsync(cancellationToken);
            await Context.UnitOfWork.CommitTransactionAsync(cancellationToken);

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
            await Context.UnitOfWork.SaveChangesAsync(cancellationToken);
            await Context.UnitOfWork.CommitTransactionAsync(cancellationToken);

            Logger.Information($"Successfully deactivated room: {roomId}", logSource);
        }
        catch (Exception ex)
        {
            await Context.UnitOfWork.RollbackTransactionAsync(cancellationToken);
            Logger.Error($"Error deactivating room: {ex.Message}", ex, logSource);
            throw;
        }
    }
}
