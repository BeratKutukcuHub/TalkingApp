using TalkingAppMvp.App.Shared.Application.Interfaces;

namespace TalkingAppMvp.APP.Identity.Application.Services;

public interface IUserService : IGenericService<Domain.Entities.User>
{
    Task<Domain.Entities.User?> GetByIdWithRolesAsync(Guid id, CancellationToken cancellationToken);
    Task<Guid> RegisterUserAsync(string username, string email, string password, string firstName, string lastName, Guid planId, CancellationToken cancellationToken);
    Task<(Guid UserId, string AccessToken, string RefreshToken)> LoginUserAsync(string emailOrUsername, string password, CancellationToken cancellationToken);
    Task<string> RefreshTokenAsync(string refreshToken, CancellationToken cancellationToken);
}
