namespace TalkingAppMvp.APP.Identity.Application.Interfaces;

public interface IGenerateJwt
{
    string GenerateAccessToken(Guid userId, string email, List<string> roles);
}
