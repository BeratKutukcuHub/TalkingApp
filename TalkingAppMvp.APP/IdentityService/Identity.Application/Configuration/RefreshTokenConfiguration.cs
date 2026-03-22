namespace TalkingAppMvp.APP.Identity.Application.Configuration;

public sealed class RefreshTokenConfiguration
{
    public int ExpirationDay { get; set; } = 7;
}