using MassTransit;
using MediatR;
using TalkingAppMvp.App.Shared.Application.Events;
using TalkingAppMvp.APP.Shared.Application.Events.Envelope;
using TalkingAppMvp.App.Shared.Application.Events.Mediatr;
using TalkingAppMvp.App.Shared.Application.Events.Message;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Services;
using TalkingAppMvp.App.Shared.Domain;
using TalkingAppMvp.App.Shared.Domain.Enums;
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
    private readonly IPublisher _publisher;
    private readonly IPublishEndpoint _publishEndpoint;

    public UserService(
        IUserRepository userRepository,
        IServiceContext context,
        ILogSerilog<Domain.Entities.User> logger,
        IPasswordHasher passwordHasher,
        IGenerateJwt generateJwt,
        IProfileRepository profileRepository,
        IPublisher publisher,
        IPublishEndpoint publishEndpoint) 
        : base(userRepository, context, logger)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _generateJwt = generateJwt;
        _profileRepository = profileRepository;
        _publisher = publisher;
        _publishEndpoint = publishEndpoint;
    }

    public async Task<Domain.Entities.User?> GetByIdWithRolesAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _userRepository.GetByIdWithRolesAsync(id, cancellationToken);
    }

    public async Task<Guid> RegisterUserAsync(string username, string email, string password, string firstName, string lastName, Guid planId, CancellationToken cancellationToken)
    {
        Logger.Information("User registration started for username: {Username}, email: {Email}", new LogSource(nameof(UserService), nameof(RegisterUserAsync)), username, email);

        if (await _userRepository.ExistsByUsernameAsync(username, cancellationToken))
        {
            Logger.Error("Username already exists: {Username}", new Exception("Duplicate username"), new LogSource(nameof(UserService), nameof(RegisterUserAsync)), username);
            throw new DuplicateUsernameException(
                $"Username '{username}' already exists",
                nameof(UserService),
                nameof(RegisterUserAsync));
        }

        if (await _userRepository.ExistsByEmailAsync(email, cancellationToken))
        {
            Logger.Error("Email already exists: {Email}", new Exception("Duplicate email"), new LogSource(nameof(UserService), nameof(RegisterUserAsync)), email);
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
                var token = RefreshToken.GenerateNew();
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

            var user = new Domain.Entities.User(username, email, passwordHash, firstName, lastName, planId);
            user.UpdateRefreshToken(refreshToken);
            user.SetAuditInfo(Context.CurrentUser.Id);

            var userInfo = await AddAsync(user, cancellationToken);
            
            var profile = new Domain.Entities.Profile(userInfo.Id);
            profile.SetAuditInfo(Context.CurrentUser.Id);
            await _profileRepository.AddAsync(profile, cancellationToken);
            
            await _publisher.Publish(new UserRegisteredEvent(
                userInfo.Id,
                userInfo.Username,
                userInfo.Email,
                userInfo.FirstName,
                userInfo.LastName,
                userInfo.PlanId), cancellationToken);

            var correlationId = Guid.NewGuid().ToString();
            
            await _publishEndpoint.Publish(EventEnvelope<NotificationRequestedEvent>.Create(
                eventType: "NotificationRequested",
                userId: userInfo.Id,
                correlationId: correlationId,
                _event: new NotificationRequestedEvent(
                    UserId: userInfo.Id,
                    RecipientEmail: userInfo.Email,
                    NotificationType: NotificationType.UserRegistered,
                    FullName: $"{userInfo.FirstName} {userInfo.LastName}"
                )
            ), cancellationToken);

            await _publishEndpoint.Publish(new AuditLogEvent(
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

            await Context.UnitOfWork.SaveChangesAsync(cancellationToken);
            await Context.UnitOfWork.CommitTransactionAsync(cancellationToken);

            Logger.Information("User registered successfully - UserId: {UserId}, Username: {Username}", new LogSource(nameof(UserService), nameof(RegisterUserAsync)), user.Id, user.Username);

            return user.Id;
        }
        catch
        {
            await Context.UnitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    public async Task<(Guid UserId, string AccessToken, string RefreshToken)> LoginUserAsync(string emailOrUsername, string password, CancellationToken cancellationToken)
    {
        Logger.Information("Login attempt for: {EmailOrUsername}", new LogSource(nameof(UserService), nameof(LoginUserAsync)), emailOrUsername);

        var user = await _userRepository.GetByEmailAsync(emailOrUsername, cancellationToken, tracking: true);
        
        if (user == null)
        {
            user = await _userRepository.GetByUsernameAsync(emailOrUsername, cancellationToken, tracking: true);
        }

        if (user == null)
        {
            Logger.Warning("Login failed: User not found - {EmailOrUsername}", new LogSource(nameof(UserService), nameof(LoginUserAsync)), emailOrUsername);
            throw new InvalidCredentialsException(
                "Invalid email/username or password",
                nameof(UserService),
                nameof(LoginUserAsync));
        }

        if (!_passwordHasher.VerifyPassword(password, user.PasswordHash))
        {
            Logger.Warning("Login failed: Invalid password for user - {UserId}", new LogSource(nameof(UserService), nameof(LoginUserAsync)), user.Id);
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
                var token = RefreshToken.GenerateNew();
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
            await Context.UnitOfWork.SaveChangesAsync(cancellationToken);

            var userWithRoles = await _userRepository.GetByIdWithRolesAsync(user.Id, cancellationToken);
            var roles = userWithRoles?.UserRoles.Select(ur => ur.Role.Name).ToList() ?? new List<string>();

            var accessToken = _generateJwt.GenerateAccessToken(user.Id, user.Email, roles);

            await _publishEndpoint.Publish(new AuditLogEvent(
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

            await Context.UnitOfWork.SaveChangesAsync(cancellationToken);

            await Context.UnitOfWork.CommitTransactionAsync(cancellationToken);

            Logger.Information("User logged in successfully - UserId: {UserId}, Username: {Username}", new LogSource(nameof(UserService), nameof(LoginUserAsync)), user.Id, user.Username);

            return (user.Id, accessToken, newRefreshToken.Token);
        }
        catch
        {
            await Context.UnitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    public async Task<string> RefreshTokenAsync(string refreshToken, CancellationToken cancellationToken)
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
            var token = RefreshToken.GenerateNew();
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

        await UpdateAsync(user, cancellationToken);

        return newRefreshToken.Token;
    }
}
