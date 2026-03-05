namespace TalkingAppMvp.App.Shared.Application.Interfaces
{
    public interface IRedisCache
    {
        Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken);
        Task SetAsync<T>(string key, T value, Action<CacheOptions> opt, CancellationToken cancellationToken);
        Task RemoveAsync(string key, CancellationToken cancellationToken);
    }
    public record CacheOptions(int AbsoluteExpirationMinutes, int SlidingExpirationMinutes);
}