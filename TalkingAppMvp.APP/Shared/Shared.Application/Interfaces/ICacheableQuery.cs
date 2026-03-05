namespace TalkingAppMvp.App.Shared.Application.Interfaces;

public interface ICacheableQuery
{
    string CacheKey { get; }
    int AbsoluteExpirationMinutes { get; }
    int SlidingExpirationMinutes { get; }
}
