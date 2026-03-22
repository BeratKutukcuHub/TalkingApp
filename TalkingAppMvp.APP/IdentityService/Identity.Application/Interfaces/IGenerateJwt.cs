using TalkingAppMvp.APP.Identity.Domain.Entities;

namespace TalkingAppMvp.APP.Identity.Application.Interfaces;

public interface IGenerateJwt
{
    string GenerateAccessToken(User user, List<string> roles);
}
