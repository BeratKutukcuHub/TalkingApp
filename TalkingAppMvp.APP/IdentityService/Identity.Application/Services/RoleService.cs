using MassTransit;
using TalkingAppMvp.App.Shared.Application.Events;
using TalkingAppMvp.App.Shared.Application.Events.Message;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Services;
using TalkingAppMvp.App.Shared.Domain;
using TalkingAppMvp.APP.Identity.Application.Interfaces;
using TalkingAppMvp.APP.Identity.Domain.Entities;
using TalkingAppMvp.APP.Identity.Domain.Exceptions;

namespace TalkingAppMvp.APP.Identity.Application.Services;

public class RoleService : GenericService<Domain.Entities.Role>, IRoleService
{
    private readonly IRoleRepository _roleRepository;
    private readonly IUserService _userService;
    private readonly IPublishEndpoint _publishEndpoint;

    public RoleService(
        IRoleRepository roleRepository,
        IServiceContext context,
        ILogSerilog<Domain.Entities.Role> logger,
        IUserService userService,
        IPublishEndpoint publishEndpoint) 
        : base(roleRepository, context, logger)
    {
        _roleRepository = roleRepository;
        _userService = userService;
        _publishEndpoint = publishEndpoint;
    }

    public async Task<List<Domain.Entities.Role>> GetActiveRolesAsync(CancellationToken cancellationToken)
    {
        return await _roleRepository.GetActiveRolesAsync(cancellationToken);
    }

    public async Task<Guid> CreateRoleAsync(string name, string description, CancellationToken cancellationToken)
    {
        if (await _roleRepository.ExistsByNameAsync(name, cancellationToken))
        {
            Logger.Warning("Role creation failed: Role name already exists - {RoleName}", new LogSource(nameof(RoleService), nameof(CreateRoleAsync)), name);
            throw new DuplicateRoleException(
                $"Role with name '{name}' already exists",
                nameof(RoleService),
                nameof(CreateRoleAsync));
        }

        await Context.UnitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var role = new Domain.Entities.Role(name, description);
            role.SetAuditInfo(Context.CurrentUser.Id);

            await AddAsync(role, cancellationToken);

            await _publishEndpoint.Publish(new AuditLogEvent(
                ServiceType: "Identity",
                EntityName: nameof(Domain.Entities.Role),
                EntityId: role.Id.ToString(),
                Action: "CREATE",
                OldValues: null,
                NewValues: $"Name: {role.Name}, Description: {role.Description}",
                UserId: Context.CurrentUser.Id,
                IpAddress: Context.CurrentUser.IpAddress,
                UserAgent: Context.CurrentUser.UserAgent
            ), cancellationToken);

            await Context.UnitOfWork.SaveChangesAsync(cancellationToken);
            await Context.UnitOfWork.CommitTransactionAsync(cancellationToken);

            return role.Id;
        }
        catch
        {
            await Context.UnitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    public async Task<Guid> UpdateRoleAsync(Guid roleId, string name, string description, CancellationToken cancellationToken)
    {
        await Context.UnitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var role = await GetByIdAsync(roleId, cancellationToken, tracking: true);

            if (role == null)
            {
                Logger.Warning("Role update failed: Role not found - {RoleId}", new LogSource(nameof(RoleService), nameof(UpdateRoleAsync)), roleId);
                throw new RoleNotFoundException(
                    $"Role with ID '{roleId}' not found",
                    nameof(RoleService),
                    nameof(UpdateRoleAsync));
            }

            var existingRole = await _roleRepository.GetByNameAsync(name, cancellationToken);
            if (existingRole != null && existingRole.Id != roleId)
            {
                Logger.Warning("Role update failed: Role name already exists - {RoleName}", new LogSource(nameof(RoleService), nameof(UpdateRoleAsync)), name);
                throw new DuplicateRoleException(
                    $"Role with name '{name}' already exists",
                    nameof(RoleService),
                    nameof(UpdateRoleAsync));
            }

            var oldValues = $"Name: {role.Name}, Description: {role.Description}";

            role.UpdateName(name);
            role.UpdateDescription(description);
            role.SetAuditInfo(Context.CurrentUser.Id, isUpdate: true);

            await UpdateAsync(role, cancellationToken);

            await _publishEndpoint.Publish(new AuditLogEvent(
                ServiceType: "Identity",
                EntityName: nameof(Domain.Entities.Role),
                EntityId: role.Id.ToString(),
                Action: "UPDATE",
                OldValues: oldValues,
                NewValues: $"Name: {role.Name}, Description: {role.Description}",
                UserId: Context.CurrentUser.Id,
                IpAddress: Context.CurrentUser.IpAddress,
                UserAgent: Context.CurrentUser.UserAgent
            ), cancellationToken);

            await Context.UnitOfWork.SaveChangesAsync(cancellationToken);
            await Context.UnitOfWork.CommitTransactionAsync(cancellationToken);

            return role.Id;
        }
        catch
        {
            await Context.UnitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    public async Task<bool> ActivateRoleAsync(Guid roleId, CancellationToken cancellationToken)
    {
        await Context.UnitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var role = await GetByIdAsync(roleId, cancellationToken, tracking: true);

            if (role == null)
            {
                Logger.Warning("Role activation failed: Role not found - {RoleId}", new LogSource(nameof(RoleService), nameof(ActivateRoleAsync)), roleId);
                throw new RoleNotFoundException(
                    $"Role with ID '{roleId}' not found",
                    nameof(RoleService),
                    nameof(ActivateRoleAsync));
            }

            role.Activate();
            role.SetAuditInfo(Context.CurrentUser.Id, isUpdate: true);

            await UpdateAsync(role, cancellationToken);
            await Context.UnitOfWork.SaveChangesAsync(cancellationToken);

            await _publishEndpoint.Publish(new AuditLogEvent(
                ServiceType: "Identity",
                EntityName: nameof(Domain.Entities.Role),
                EntityId: role.Id.ToString(),
                Action: "ACTIVATE",
                OldValues: "IsActive: false",
                NewValues: "IsActive: true",
                UserId: Context.CurrentUser.Id,
                IpAddress: Context.CurrentUser.IpAddress,
                UserAgent: Context.CurrentUser.UserAgent
            ), cancellationToken);

            await Context.UnitOfWork.SaveChangesAsync(cancellationToken);

            await Context.UnitOfWork.CommitTransactionAsync(cancellationToken);

            return true;
        }
        catch
        {
            await Context.UnitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    public async Task<bool> DeactivateRoleAsync(Guid roleId, CancellationToken cancellationToken)
    {
        await Context.UnitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var role = await GetByIdAsync(roleId, cancellationToken, tracking: true);

            if (role == null)
            {
                Logger.Warning("Role deactivation failed: Role not found - {RoleId}", new LogSource(nameof(RoleService), nameof(DeactivateRoleAsync)), roleId);
                throw new RoleNotFoundException(
                    $"Role with ID '{roleId}' not found",
                    nameof(RoleService),
                    nameof(DeactivateRoleAsync));
            }

            role.Deactivate();
            role.SetAuditInfo(Context.CurrentUser.Id, isUpdate: true);

            await UpdateAsync(role, cancellationToken);
            await Context.UnitOfWork.SaveChangesAsync(cancellationToken);

            await _publishEndpoint.Publish(new AuditLogEvent(
                ServiceType: "Identity",
                EntityName: nameof(Domain.Entities.Role),
                EntityId: role.Id.ToString(),
                Action: "DEACTIVATE",
                OldValues: "IsActive: true",
                NewValues: "IsActive: false",
                UserId: Context.CurrentUser.Id,
                IpAddress: Context.CurrentUser.IpAddress,
                UserAgent: Context.CurrentUser.UserAgent
            ), cancellationToken);

            await Context.UnitOfWork.SaveChangesAsync(cancellationToken);

            await Context.UnitOfWork.CommitTransactionAsync(cancellationToken);

            return true;
        }
        catch
        {
            await Context.UnitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    public async Task<bool> AssignRoleToUserAsync(Guid userId, Guid roleId, CancellationToken cancellationToken)
    {
        await Context.UnitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var user = await _userService.GetByIdWithRolesAsync(userId, cancellationToken);

            if (user == null)
            {
                Logger.Warning("Role assignment failed: User not found - {UserId}", new LogSource(nameof(RoleService), nameof(AssignRoleToUserAsync)), userId);
                throw new UserNotFoundException(
                    $"User with ID '{userId}' not found",
                    nameof(RoleService),
                    nameof(AssignRoleToUserAsync));
            }

            var role = await GetByIdAsync(roleId, cancellationToken);

            if (role == null)
            {
                Logger.Warning("Role assignment failed: Role not found - {RoleId}", new LogSource(nameof(RoleService), nameof(AssignRoleToUserAsync)), roleId);
                throw new RoleNotFoundException(
                    $"Role with ID '{roleId}' not found",
                    nameof(RoleService),
                    nameof(AssignRoleToUserAsync));
            }

            if (!role.IsActive)
            {
                Logger.Warning("Role assignment failed: Role is not active - {RoleId}", new LogSource(nameof(RoleService), nameof(AssignRoleToUserAsync)), roleId);
                throw new RoleNotActiveException(
                    $"Role '{role.Name}' is not active",
                    nameof(RoleService),
                    nameof(AssignRoleToUserAsync));
            }

            if (user.UserRoles.Any(ur => ur.RoleId == roleId))
            {
                Logger.Warning("Role assignment failed: User already has this role - UserId: {UserId}, RoleId: {RoleId}", new LogSource(nameof(RoleService), nameof(AssignRoleToUserAsync)), userId, roleId);
                throw new DuplicateUserRoleException(
                    $"User already has role '{role.Name}'",
                    nameof(RoleService),
                    nameof(AssignRoleToUserAsync));
            }

            var userRole = new UserRole(userId, roleId);
            user.UserRoles.Add(userRole);
            user.SetAuditInfo(Context.CurrentUser.Id, isUpdate: true);

            await _userService.UpdateAsync(user, cancellationToken);
            await Context.UnitOfWork.SaveChangesAsync(cancellationToken);

            await _publishEndpoint.Publish(new AuditLogEvent(
                ServiceType: "Identity",
                EntityName: nameof(Domain.Entities.User),
                EntityId: user.Id.ToString(),
                Action: "ASSIGN_ROLE",
                OldValues: null,
                NewValues: $"Assigned role: {role.Name} (RoleId: {role.Id})",
                UserId: Context.CurrentUser.Id,
                IpAddress: Context.CurrentUser.IpAddress,
                UserAgent: Context.CurrentUser.UserAgent
            ), cancellationToken);

            await Context.UnitOfWork.SaveChangesAsync(cancellationToken);

            await Context.UnitOfWork.CommitTransactionAsync(cancellationToken);

            return true;
        }
        catch
        {
            await Context.UnitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    public async Task<bool> RemoveRoleFromUserAsync(Guid userId, Guid roleId, CancellationToken cancellationToken)
    {
        await Context.UnitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var user = await _userService.GetByIdWithRolesAsync(userId, cancellationToken);

            if (user == null)
            {
                Logger.Warning("Role removal failed: User not found - {UserId}", new LogSource(nameof(RoleService), nameof(RemoveRoleFromUserAsync)), userId);
                throw new UserNotFoundException(
                    $"User with ID '{userId}' not found",
                    nameof(RoleService),
                    nameof(RemoveRoleFromUserAsync));
            }

            var role = await GetByIdAsync(roleId, cancellationToken);

            if (role == null)
            {
                Logger.Warning("Role removal failed: Role not found - {RoleId}", new LogSource(nameof(RoleService), nameof(RemoveRoleFromUserAsync)), roleId);
                throw new RoleNotFoundException(
                    $"Role with ID '{roleId}' not found",
                    nameof(RoleService),
                    nameof(RemoveRoleFromUserAsync));
            }

            if (role.Name.Equals("User", StringComparison.OrdinalIgnoreCase))
            {
                Logger.Warning("Role removal failed: Cannot remove default role - {RoleName}", new LogSource(nameof(RoleService), nameof(RemoveRoleFromUserAsync)), role.Name);
                throw new InvalidOperationException("Cannot remove default 'User' role");
            }

            var userRole = user.UserRoles.FirstOrDefault(ur => ur.RoleId == roleId);

            if (userRole == null)
            {
                Logger.Warning("Role removal failed: User does not have this role - UserId: {UserId}, RoleId: {RoleId}", new LogSource(nameof(RoleService), nameof(RemoveRoleFromUserAsync)), userId, roleId);
                throw new UserRoleNotFoundException(
                    $"User does not have role '{role.Name}'",
                    nameof(RoleService),
                    nameof(RemoveRoleFromUserAsync));
            }

            user.UserRoles.Remove(userRole);
            user.SetAuditInfo(Context.CurrentUser.Id, isUpdate: true);

            await _userService.UpdateAsync(user, cancellationToken);

            await _publishEndpoint.Publish(new AuditLogEvent(
                ServiceType: "Identity",
                EntityName: nameof(Domain.Entities.User),
                EntityId: user.Id.ToString(),
                Action: "REMOVE_ROLE",
                OldValues: $"Removed role: {role.Name} (RoleId: {role.Id})",
                NewValues: null,
                UserId: Context.CurrentUser.Id,
                IpAddress: Context.CurrentUser.IpAddress,
                UserAgent: Context.CurrentUser.UserAgent
            ), cancellationToken);

            await Context.UnitOfWork.SaveChangesAsync(cancellationToken);
            await Context.UnitOfWork.CommitTransactionAsync(cancellationToken);

            return true;
        }
        catch
        {
            await Context.UnitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }
}
