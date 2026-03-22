using TalkingAppMvp.APP.Message.Application.Interfaces;
using TalkingAppMvp.APP.Message.Domain.Entities;
using TalkingAppMvp.APP.Message.Domain.Enums;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Providers;
using TalkingAppMvp.App.Shared.Application.Services;
using TalkingAppMvp.App.Shared.Application.Events.Message;
using TalkingAppMvp.App.Shared.Domain;

namespace TalkingAppMvp.APP.Message.Application.Services;

public class RoomInviteService : GenericService<RoomInvite>, IRoomInviteService
{
    private readonly IRoomInviteRepository _repository;
    private readonly IRoomMemberService _roomMemberService;

    public RoomInviteService(
        IRoomInviteRepository repository,
        IRoomMemberService roomMemberService,
        IServiceContext context,
        ILogSerilog<RoomInvite> logger)
        : base(repository, context, logger)
    {
        _repository = repository;
        _roomMemberService = roomMemberService;
    }

    public async Task<RoomInvite> CreateInviteAsync(Guid roomId, Guid inviterId, Guid invitedUserId, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(RoomInviteService), nameof(CreateInviteAsync));
        Logger.Information($"Creating invite for room: {roomId}, inviter: {inviterId}, invited: {invitedUserId}", logSource);

        try
        {
            var existingInvite = await _repository.GetPendingInviteAsync(roomId, invitedUserId, cancellationToken);
            if (existingInvite != null)
            {
                Logger.Warning($"Pending invite already exists for user {invitedUserId} in room {roomId}", logSource);
                throw new InvalidOperationException("User already has a pending invite for this room");
            }

            await Context.UnitOfWork.BeginTransactionAsync(cancellationToken);

            // IMPORTANT: do not add the invited user as a room member here.
            // membership is granted only when the invite is accepted via AcceptInviteAsync.
            var invite = RoomInvite.Create(roomId, inviterId, invitedUserId);
            await _repository.AddAsync(invite, cancellationToken);

            await Context.UnitOfWork.CommitTransactionAsync(cancellationToken);

            try
            {
                await Context.MessageBus.PublishAsync(new UserInvitedToRoomEvent(
                    inviterId,
                    invitedUserId,
                    roomId,
                    DateTime.UtcNow
                ), cancellationToken);

                await Context.MessageBus.PublishAsync(new AuditLogEvent(
                    ServiceType: "Message",
                    EntityName: nameof(RoomInvite),
                    EntityId: invite.Id.ToString(),
                    Action: "CREATE",
                    OldValues: null,
                    NewValues: $"RoomId: {roomId}, InviterId: {inviterId}, InvitedUserId: {invitedUserId}",
                    UserId: Context.CurrentUser.Id,
                    IpAddress: Context.CurrentUser.IpAddress,
                    UserAgent: Context.CurrentUser.UserAgent
                ), cancellationToken);
            }
            catch (Exception eventEx)
            {
                Logger.Error($"Event publishing failed: {eventEx.Message}", eventEx, logSource);
            }

            Logger.Information($"Successfully created invite: {invite.Id}", logSource);
            return invite;
        }
        catch (Exception ex)
        {
            await Context.UnitOfWork.RollbackTransactionAsync(cancellationToken);
            Logger.Error($"Error creating invite: {ex.Message}", ex, logSource);
            throw;
        }
    }

    public async Task<RoomInvite> AcceptInviteAsync(Guid inviteId, Guid userId, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(RoomInviteService), nameof(AcceptInviteAsync));
        Logger.Information($"Accepting invite: {inviteId} by user: {userId}", logSource);

        try
        {
            await Context.UnitOfWork.BeginTransactionAsync(cancellationToken);

            var invite = await _repository.GetByIdAsync(inviteId, cancellationToken);
            if (invite == null)
            {
                Logger.Warning($"Invite not found: {inviteId}", logSource);
                throw new InvalidOperationException("Invite not found");
            }

            if (invite.InvitedUserId != userId)
            {
                Logger.Warning($"User {userId} is not the invited user for invite {inviteId}", logSource);
                throw new InvalidOperationException("You are not authorized to accept this invite");
            }

            invite.Accept();
            await _repository.UpdateAsync(invite, cancellationToken);

            await _roomMemberService.AddMemberAsync(invite.RoomId, userId, MemberRole.Member, cancellationToken);
            
            await Context.UnitOfWork.CommitTransactionAsync(cancellationToken);

            try
            {
                await Context.MessageBus.PublishAsync(new RoomInviteAcceptedEvent(
                    userId,
                    invite.RoomId,
                    DateTime.UtcNow
                ), cancellationToken);

                await Context.MessageBus.PublishAsync(new AuditLogEvent(
                    ServiceType: "Message",
                    EntityName: nameof(RoomInvite),
                    EntityId: invite.Id.ToString(),
                    Action: "ACCEPT",
                    OldValues: null,
                    NewValues: $"RoomId: {invite.RoomId}, UserId: {userId}",
                    UserId: Context.CurrentUser.Id,
                    IpAddress: Context.CurrentUser.IpAddress,
                    UserAgent: Context.CurrentUser.UserAgent
                ), cancellationToken);
            }
            catch (Exception eventEx)
            {
                Logger.Error($"Event publishing failed: {eventEx.Message}", eventEx, logSource);
            }

            Logger.Information($"Successfully accepted invite: {inviteId}", logSource);
            return invite;
        }
        catch (Exception ex)
        {
            await Context.UnitOfWork.RollbackTransactionAsync(cancellationToken);
            Logger.Error($"Error accepting invite: {ex.Message}", ex, logSource);
            throw;
        }
    }

    public async Task<RoomInvite> RejectInviteAsync(Guid inviteId, Guid userId, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(RoomInviteService), nameof(RejectInviteAsync));
        Logger.Information($"Rejecting invite: {inviteId} by user: {userId}", logSource);

        try
        {
            await Context.UnitOfWork.BeginTransactionAsync(cancellationToken);

            var invite = await _repository.GetByIdAsync(inviteId, cancellationToken);
            if (invite == null)
            {
                Logger.Warning($"Invite not found: {inviteId}", logSource);
                throw new InvalidOperationException("Invite not found");
            }

            if (invite.InvitedUserId != userId)
            {
                Logger.Warning($"User {userId} is not the invited user for invite {inviteId}", logSource);
                throw new InvalidOperationException("You are not authorized to reject this invite");
            }

            invite.Reject();
            await _repository.UpdateAsync(invite, cancellationToken);
            await Context.UnitOfWork.CommitTransactionAsync(cancellationToken);

            try
            {
                await Context.MessageBus.PublishAsync(new AuditLogEvent(
                    ServiceType: "Message",
                    EntityName: nameof(RoomInvite),
                    EntityId: invite.Id.ToString(),
                    Action: "REJECT",
                    OldValues: null,
                    NewValues: $"RoomId: {invite.RoomId}, UserId: {userId}",
                    UserId: Context.CurrentUser.Id,
                    IpAddress: Context.CurrentUser.IpAddress,
                    UserAgent: Context.CurrentUser.UserAgent
                ), cancellationToken);
            }
            catch (Exception eventEx)
            {
                Logger.Error($"Event publishing failed: {eventEx.Message}", eventEx, logSource);
            }

            Logger.Information($"Successfully rejected invite: {inviteId}", logSource);
            return invite;
        }
        catch (Exception ex)
        {
            await Context.UnitOfWork.RollbackTransactionAsync(cancellationToken);
            Logger.Error($"Error rejecting invite: {ex.Message}", ex, logSource);
            throw;
        }
    }

    public async Task<List<RoomInvite>> GetUserInvitesAsync(Guid userId, InviteStatus? status, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(RoomInviteService), nameof(GetUserInvitesAsync));
        Logger.Information($"Getting invites for user: {userId}, status: {status}", logSource);

        return await _repository.GetUserInvitesAsync(userId, status, cancellationToken);
    }
}

