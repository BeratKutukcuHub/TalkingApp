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
using TalkingAppMvp.App.Shared.Application.Events.Subscriber;
using MassTransit;

namespace TalkingAppMvp.APP.Message.Application.Services;

public class RoomMemberService : GenericService<RoomMember>, IRoomMemberService
{
    private readonly IRoomMemberRepository _repository;
    private readonly IRoomRepository _roomRepository;
    private readonly IMediator _mediator;
    private readonly IPublishEndpoint _publishEndpoint;

    public RoomMemberService(
        IRoomMemberRepository repository,
        IRoomRepository roomRepository,
        IServiceContext context,
        ILogSerilog<RoomMember> logger,
        IMediator mediator,
        IPublishEndpoint publishEndpoint)
        : base(repository, context, logger)
    {
        _repository = repository;
        _roomRepository = roomRepository;
        _mediator = mediator;
        _publishEndpoint = publishEndpoint;
    }

    public async Task<RoomMember> AddMemberAsync(Guid roomId, Guid userId, MemberRole role, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(RoomMemberService), nameof(AddMemberAsync));
        Logger.Information($"Adding member {userId} to room {roomId} with role {role}", logSource);

        try
        {
            var usageCheckCommand = new UpdateSubscriberUsageCommand(
                Context.CurrentUser.Id,
                Context.CurrentUser.PlanId,
                UsageType.RoomJoined
            );

            var usageResult = await _mediator.Send(usageCheckCommand, cancellationToken);

            if (!usageResult.Success)
            {
                Logger.Warning($"Room join limit exceeded for user: {userId}. {usageResult.ErrorMessage}", logSource);
                throw new InvalidOperationException(usageResult.ErrorMessage ?? "Room join limit exceeded");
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

            await Context.UnitOfWork.SaveChangesAsync(cancellationToken);
            await Context.UnitOfWork.CommitTransactionAsync(cancellationToken);

            await _publishEndpoint.Publish(new RoomJoinedEvent(
                Context.CurrentUser.Id,
                Context.CurrentUser.PlanId,
                DateTime.UtcNow,
                roomId
            ), cancellationToken);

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

            await Context.UnitOfWork.SaveChangesAsync(cancellationToken);
            await Context.UnitOfWork.CommitTransactionAsync(cancellationToken);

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

            member.UpdateRole(newRole);
            await _repository.UpdateAsync(member, cancellationToken);

            await Context.UnitOfWork.SaveChangesAsync(cancellationToken);
            await Context.UnitOfWork.CommitTransactionAsync(cancellationToken);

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
                await Context.UnitOfWork.SaveChangesAsync(cancellationToken);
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
}
