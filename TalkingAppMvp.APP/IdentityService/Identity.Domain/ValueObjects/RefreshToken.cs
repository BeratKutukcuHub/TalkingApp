namespace TalkingAppMvp.APP.Identity.Domain.ValueObjects;

public class RefreshToken
{
    public string Token { get; private set; }
    public bool IsRevoked { get; private set; }
    public DateTime? RevokedAt { get; private set; }
    public DateTime ExpiresAt { get; private set; }

    private RefreshToken(string token, DateTime expiresAt)
    {
        Token = token;
        IsRevoked = false;
        RevokedAt = null;
        ExpiresAt = expiresAt;
    }

    public static RefreshToken GenerateNew(int expirationDays = 7)
    {
        return new RefreshToken(Guid.NewGuid().ToString(), DateTime.UtcNow.AddDays(expirationDays));
    }

    public void Revoke()
    {
        IsRevoked = true;
        RevokedAt = DateTime.UtcNow;
    }

    public bool IsExpired()
    {
        return DateTime.UtcNow >= ExpiresAt;
    }
}
