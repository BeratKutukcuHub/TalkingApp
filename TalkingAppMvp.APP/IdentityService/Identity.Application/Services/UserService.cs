using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using TalkingAppMvp.App.Shared.Application.Events;
using TalkingAppMvp.APP.Shared.Application.Events.Envelope;
using TalkingAppMvp.App.Shared.Application.Events.Mediatr;
using TalkingAppMvp.App.Shared.Application.Events.Message;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Services;
using TalkingAppMvp.App.Shared.Domain;
using TalkingAppMvp.App.Shared.Domain.Enums;
using TalkingAppMvp.APP.Identity.Application.Configuration;
using TalkingAppMvp.APP.Identity.Application.Interfaces;
using TalkingAppMvp.APP.Identity.Domain.Exceptions;
using TalkingAppMvp.APP.Identity.Domain.ValueObjects;

namespace TalkingAppMvp.APP.Identity.Application.Services;

public class UserService : GenericService<Domain.Entities.User>, IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IGenerateJwt _generateJwt;
    private readonly IProfileRepository _profileRepository;
    private readonly RefreshTokenConfiguration _refreshTokenConfig;

    public UserService(
        IUserRepository userRepository,
        IServiceContext context,
        ILogSerilog<Domain.Entities.User> logger,
        IPasswordHasher passwordHasher,
        IGenerateJwt generateJwt,
        IProfileRepository profileRepository,
        IOptions<RefreshTokenConfiguration> refreshTokenConfig) 
        : base(userRepository, context, logger)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _generateJwt = generateJwt;
        _profileRepository = profileRepository;
        _refreshTokenConfig = refreshTokenConfig.Value;
    }

    public async Task<Domain.Entities.User?> GetByIdWithRolesAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _userRepository.GetByIdWithRolesAsync(id, cancellationToken);
    }

    public async Task<Domain.Entities.User?> GetByUsernameAsync(string username, CancellationToken cancellationToken)
    {
        return await _userRepository.GetByUsernameAsync(username, cancellationToken);
    }

    public async Task<List<Domain.Entities.User>> SearchUsersAsync(string query, CancellationToken cancellationToken)
    {
        return await _userRepository.SearchUsersAsync(query, cancellationToken);
    }

    public async Task<Guid> RegisterUserAsync(string username, string email, string password, string firstName, string lastName, Guid planId, CancellationToken cancellationToken)
    {
        Logger.Information("User registration started", new LogSource(nameof(UserService), nameof(RegisterUserAsync)));

        if (await _userRepository.ExistsByUsernameAsync(username, cancellationToken))
        {
            Logger.Error("Username already exists", new Exception("Duplicate username"), new LogSource(nameof(UserService), nameof(RegisterUserAsync)));
            throw new DuplicateUsernameException(
                $"Username '{username}' already exists",
                nameof(UserService),
                nameof(RegisterUserAsync));
        }

        if (await _userRepository.ExistsByEmailAsync(email, cancellationToken))
        {
            Logger.Error("Email already exists", new Exception("Duplicate email"), new LogSource(nameof(UserService), nameof(RegisterUserAsync)));
            throw new DuplicateEmailException(
                $"Email '{email}' already exists",
                nameof(UserService),
                nameof(RegisterUserAsync));
        }

        await Context.UnitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var passwordHash = _passwordHasher.HashPassword(password);
            
            RefreshToken refreshToken = null;
            for (int attempt = 0; attempt < 3; attempt++)
            {
                var token = RefreshToken.GenerateNew(_refreshTokenConfig.ExpirationDay);
                bool exists = await _userRepository.ExistsByRefreshTokenAsync(token.Token, cancellationToken);
                if (!exists)
                {
                    refreshToken = token;
                    break;
                }
            }

            if (refreshToken == null)
            {
                Logger.Error("Failed to generate unique refresh token after 3 attempts", new Exception("Token generation failed"), new LogSource(nameof(UserService), nameof(RegisterUserAsync)));
                throw new TokenGenerationException(
                    "Failed to generate unique refresh token after maximum retries",
                    nameof(UserService),
                    nameof(RegisterUserAsync));
            }

            var user = new Domain.Entities.User(username, email, passwordHash, firstName, lastName, null, planId);
            user.UpdateRefreshToken(refreshToken);
            user.SetAuditInfo(Context.CurrentUser.Id);

            var userInfo = await _userRepository.AddAsync(user, cancellationToken);
            
            var profile = new Domain.Entities.Profile(userInfo.Id);
            profile.SetAuditInfo(Context.CurrentUser.Id);
            await _profileRepository.AddAsync(profile, cancellationToken);
            
            await Context.UnitOfWork.CommitTransactionAsync(cancellationToken);

            // Event publishing after transaction commit
            await PublishUserRegistrationEventsAsync(userInfo, cancellationToken);

            Logger.Information("User registered successfully", new LogSource(nameof(UserService), nameof(RegisterUserAsync)));

            return user.Id;
        }
        catch(Exception ex)
        {
            await Context.UnitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    public async Task<(Guid UserId, string AccessToken, string RefreshToken)> LoginUserAsync(string emailOrUsername, string password, CancellationToken cancellationToken)
    {
        Logger.Information("Login attempt", new LogSource(nameof(UserService), nameof(LoginUserAsync)));

        var user = await _userRepository.GetByEmailAsync(emailOrUsername, cancellationToken, tracking: true);
        
        if (user == null)
        {
            user = await _userRepository.GetByUsernameAsync(emailOrUsername, cancellationToken, tracking: true);
        }

        if (user == null)
        {
            Logger.Warning("Login failed: User not found", new LogSource(nameof(UserService), nameof(LoginUserAsync)));
            throw new InvalidCredentialsException(
                "Invalid email/username or password",
                nameof(UserService),
                nameof(LoginUserAsync));
        }

        if (!_passwordHasher.VerifyPassword(password, user.PasswordHash))
        {
            Logger.Warning("Login failed: Invalid password", new LogSource(nameof(UserService), nameof(LoginUserAsync)));
            throw new InvalidCredentialsException(
                "Invalid email/username or password",
                nameof(UserService),
                nameof(LoginUserAsync));
        }

        await Context.UnitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            if (user.RefreshToken != null)
            {
                user.RevokeRefreshToken();
            }

            RefreshToken newRefreshToken = null;
            for (int attempt = 0; attempt < 3; attempt++)
            {
                var token = RefreshToken.GenerateNew(_refreshTokenConfig.ExpirationDay);
                bool exists = await _userRepository.ExistsByRefreshTokenAsync(token.Token, cancellationToken);
                if (!exists)
                {
                    newRefreshToken = token;
                    break;
                }
            }

            if (newRefreshToken == null)
            {
                Logger.Error("Failed to generate unique refresh token", new Exception("Token generation failed"), new LogSource(nameof(UserService), nameof(LoginUserAsync)));
                throw new TokenGenerationException(
                    "Failed to generate unique refresh token",
                    nameof(UserService),
                    nameof(LoginUserAsync));
            }

            user.UpdateRefreshToken(newRefreshToken);
            user.SetAuditInfo(user.Id, isUpdate: true);

            await UpdateAsync(user, cancellationToken);

            var userWithRoles = await _userRepository.GetByIdWithRolesAsync(user.Id, cancellationToken);
            var roles = userWithRoles?.UserRoles.Select(ur => ur.Role.Name).ToList() ?? new List<string>();

            var accessToken = _generateJwt.GenerateAccessToken(user, roles);

            await Context.UnitOfWork.CommitTransactionAsync(cancellationToken);

            // Event publishing after transaction commit
            await PublishUserLoginEventsAsync(user, cancellationToken);

            Logger.Information("User logged in successfully", new LogSource(nameof(UserService), nameof(LoginUserAsync)));

            return (user.Id, accessToken, newRefreshToken.Token);
        }
        catch
        {
            await Context.UnitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    public async Task<(string AccessToken, string RefreshToken)> RefreshTokenAsync(string refreshToken, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByRefreshTokenAsync(refreshToken, cancellationToken, tracking: true);

        if (user == null)
        {
            Logger.Warning("Refresh token failed: User not found with token", new LogSource(nameof(UserService), nameof(RefreshTokenAsync)));
            throw new UserNotFoundException(
                "User not found with the provided refresh token",
                nameof(UserService),
                nameof(RefreshTokenAsync));
        }

        if (user.RefreshToken == null || user.RefreshToken.IsRevoked)
        {
            Logger.Warning("Refresh token failed: Token is revoked - UserId: {UserId}", new LogSource(nameof(UserService), nameof(RefreshTokenAsync)), user.Id);
            throw new RevokedTokenException(
                "Refresh token has been revoked",
                nameof(UserService),
                nameof(RefreshTokenAsync));
        }

        if (user.RefreshToken.IsExpired())
        {
            Logger.Warning("Refresh token failed: Token is expired - UserId: {UserId}", new LogSource(nameof(UserService), nameof(RefreshTokenAsync)), user.Id);
            throw new ExpiredTokenException(
                "Refresh token has expired",
                nameof(UserService),
                nameof(RefreshTokenAsync));
        }

        user.RevokeRefreshToken();

        RefreshToken newRefreshToken = null;
        for (int attempt = 0; attempt < 3; attempt++)
        {
            var token = RefreshToken.GenerateNew(_refreshTokenConfig.ExpirationDay);
            bool exists = await _userRepository.ExistsByRefreshTokenAsync(token.Token, cancellationToken);
            if (!exists)
            {
                newRefreshToken = token;
                break;
            }
        }

        if (newRefreshToken == null)
        {
            Logger.Error("Failed to generate unique refresh token", new Exception("Token generation failed"), new LogSource(nameof(UserService), nameof(RefreshTokenAsync)));
            throw new TokenGenerationException(
                "Failed to generate unique refresh token",
                nameof(UserService),
                nameof(RefreshTokenAsync));
        }

        user.UpdateRefreshToken(newRefreshToken);

        // Use EF implicit transaction for single entity update
        await UpdateAsync(user, cancellationToken);

        var userWithRoles = await _userRepository.GetByIdWithRolesAsync(user.Id, cancellationToken);
        var roles = userWithRoles?.UserRoles.Select(ur => ur.Role.Name).ToList() ?? new List<string>();
        var accessToken = _generateJwt.GenerateAccessToken(user, roles);

        return (accessToken, newRefreshToken.Token);
    }

    public async Task BanUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(UserService), nameof(BanUserAsync));

        try
        {
            await Context.UnitOfWork.BeginTransactionAsync(cancellationToken);

            var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
            if (user == null)
                throw new UserNotFoundException($"User not found: {userId}", nameof(UserService), nameof(BanUserAsync));

            user.Ban();
            await _userRepository.UpdateAsync(user, cancellationToken);

            await Context.UnitOfWork.CommitTransactionAsync(cancellationToken);

            try
            {
                await Context.MessageBus.PublishAsync(new AuditLogEvent(
                    ServiceType: "Identity",
                    EntityName: nameof(Domain.Entities.User),
                    EntityId: userId.ToString(),
                    Action: "BAN",
                    OldValues: null,
                    NewValues: "User banned",
                    UserId: Context.CurrentUser.Id,
                    IpAddress: Context.CurrentUser.IpAddress,
                    UserAgent: Context.CurrentUser.UserAgent
                ), cancellationToken);
            }
            catch (Exception eventEx)
            {
                Logger.Error($"Event publishing failed: {eventEx.Message}", eventEx, logSource);
            }
        }
        catch (Exception ex)
        {
            await Context.UnitOfWork.RollbackTransactionAsync(cancellationToken);
            Logger.Error($"Error banning user: {ex.Message}", ex, logSource);
            throw;
        }
    }

    public async Task UnbanUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(UserService), nameof(UnbanUserAsync));

        try
        {
            await Context.UnitOfWork.BeginTransactionAsync(cancellationToken);

            var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
            if (user == null)
                throw new UserNotFoundException($"User not found: {userId}", nameof(UserService), nameof(UnbanUserAsync));

            user.Unban();
            await _userRepository.UpdateAsync(user, cancellationToken);

            await Context.UnitOfWork.CommitTransactionAsync(cancellationToken);

            try
            {
                await Context.MessageBus.PublishAsync(new AuditLogEvent(
                    ServiceType: "Identity",
                    EntityName: nameof(Domain.Entities.User),
                    EntityId: userId.ToString(),
                    Action: "UNBAN",
                    OldValues: null,
                    NewValues: "User unbanned",
                    UserId: Context.CurrentUser.Id,
                    IpAddress: Context.CurrentUser.IpAddress,
                    UserAgent: Context.CurrentUser.UserAgent
                ), cancellationToken);
            }
            catch (Exception eventEx)
            {
                Logger.Error($"Event publishing failed: {eventEx.Message}", eventEx, logSource);
            }
        }
        catch (Exception ex)
        {
            await Context.UnitOfWork.RollbackTransactionAsync(cancellationToken);
            Logger.Error($"Error unbanning user: {ex.Message}", ex, logSource);
            throw;
        }
    }

    public async Task<List<TalkingAppMvp.APP.Identity.Application.DTOs.MessageDto>> GetUserMessagesAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(UserService), nameof(GetUserMessagesAsync));
        Logger.Information($"Getting messages for user: {userId}", logSource);

        // This would need to be implemented via cross-service call to MessageService
        // For now, return empty list as placeholder
        return new List<TalkingAppMvp.APP.Identity.Application.DTOs.MessageDto>();
    }

    public async Task<UserActivityResult> GetUserActivityAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
        if (user == null)
            throw new UserNotFoundException($"User not found: {userId}", nameof(UserService), nameof(GetUserActivityAsync));

        // Placeholder implementation - would need actual activity tracking
        return new UserActivityResult(
            user.Id,
            user.Username,
            user.LastLoginAt ?? DateTime.UtcNow,
            0, // Total messages - would come from MessageService
            0, // Total rooms - would come from MessageService
            user.IsActive,
            user.IsBanned,
            new List<RecentActivityResult>()
        );
    }

    public async Task<UserStatisticsResult> GetUserStatisticsAsync(CancellationToken cancellationToken = default)
    {
        var totalUsers = await _userRepository.GetTotalUserCountAsync(cancellationToken);
        var activeUsers = await _userRepository.GetActiveUserCountAsync(cancellationToken);
        var bannedUsers = await _userRepository.GetBannedUserCountAsync(cancellationToken);
        var newUsersToday = await _userRepository.GetNewUsersTodayCountAsync(cancellationToken);
        var usersByRole = await _userRepository.GetUsersByRoleAsync(cancellationToken);
        var userRegistrationsByMonth = await _userRepository.GetUserRegistrationsByMonthAsync(cancellationToken);

        return new UserStatisticsResult(
            totalUsers,
            activeUsers,
            bannedUsers,
            newUsersToday,
            usersByRole,
            userRegistrationsByMonth
        );
    }

    private async Task PublishUserRegistrationEventsAsync(Domain.Entities.User user, CancellationToken cancellationToken)
    {
        try
        {
            await Context.Publisher.Publish(new UserRegisteredEvent(
                user.Id,
                user.Username,
                user.Email,
                user.FirstName,
                user.LastName,
                user.PlanId), cancellationToken);

            var correlationId = Context.CurrentUser.CorrelationId.ToString();
            
            await Context.MessageBus.PublishAsync(EventEnvelope<NotificationRequestedEvent>.Create(
                eventType: "NotificationRequested",
                userId: user.Id,
                correlationId: correlationId,
                _event: new NotificationRequestedEvent(
                    UserId: user.Id,
                    RecipientEmail: user.Email,
                    NotificationType: NotificationType.UserRegistered,
                    FullName: $"{user.FirstName} {user.LastName}"
                )
            ), cancellationToken);

            await Context.MessageBus.PublishAsync(new AuditLogEvent(
                ServiceType: "Identity",
                EntityName: nameof(Domain.Entities.User),
                EntityId: user.Id.ToString(),
                Action: "CREATE",
                OldValues: null,
                NewValues: $"Username: {user.Username}, Email: {user.Email}",
                UserId: Context.CurrentUser.Id,
                IpAddress: null,
                UserAgent: null
            ), cancellationToken);
        }
        catch (Exception eventEx)
        {
            Logger.Error($"Event publishing failed: {eventEx.Message}", eventEx, new LogSource(nameof(UserService), nameof(PublishUserRegistrationEventsAsync)));
        }
    }

    private async Task PublishUserLoginEventsAsync(Domain.Entities.User user, CancellationToken cancellationToken)
    {
        try
        {
            await Context.MessageBus.PublishAsync(new AuditLogEvent(
                ServiceType: "Identity",
                EntityName: nameof(Domain.Entities.User),
                EntityId: user.Id.ToString(),
                Action: "LOGIN",
                OldValues: null,
                NewValues: $"User logged in: {user.Username}",
                UserId: user.Id,
                IpAddress: null,
                UserAgent: null
            ), cancellationToken);
        }
        catch (Exception eventEx)
        {
            Logger.Error($"Event publishing failed: {eventEx.Message}", eventEx, new LogSource(nameof(UserService), nameof(PublishUserLoginEventsAsync)));
        }
    }
}