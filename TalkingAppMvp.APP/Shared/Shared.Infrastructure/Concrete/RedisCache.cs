using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using TalkingAppMvp.App.Shared.Application.Interfaces;

namespace TalkingAppMvp.App.Shared.Infrastructure.Concrete
{
    public sealed class RedisCache : IRedisCache
    {
        private readonly IDistributedCache _cache;
        private readonly ILogSerilog<RedisCache> _logger;

        public RedisCache(IDistributedCache cache, ILogSerilog<RedisCache> logger)
        {
            _cache = cache;
            _logger = logger;
        }

        public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken)
        {
            try
            {
                string? result = await _cache.GetStringAsync(key, cancellationToken);
                if (result == null)
                {
                    _logger.Information("Cache is empty {CacheKey}", new LogSource(nameof(RedisCache), nameof(GetAsync)), key);
                    return default;
                }
                _logger.Information("Caching retrieved successfully. {CacheKey}", new LogSource(nameof(RedisCache), nameof(GetAsync)), key);
                return Serializer.Deserialize<T>(result);
            }
            catch (Exception ex)
            {
                _logger.Error("Cache get failed. {CacheKey}", ex, new LogSource(nameof(RedisCache), nameof(GetAsync)), key);
                return default;
            }
        }

        public async Task RemoveAsync(string key, CancellationToken cancellationToken)
        {
            var cache = await _cache.GetStringAsync(key, cancellationToken);
            if (cache != null)
            {
                _logger.Information("Caching removed successfully. {CacheKey}", new LogSource(nameof(RedisCache), nameof(RemoveAsync)), key);
                await _cache.RemoveAsync(key, cancellationToken);
                return;
            }
            _logger.Information("Cache is empty {CacheKey}", new LogSource(nameof(RedisCache), nameof(RemoveAsync)), key);
        }

        public async Task SetAsync<T>(string key, T value, Action<CacheOptions> opt, CancellationToken cancellationToken)
        {
            var optCache = new CacheOptions(5, 5);
            opt(optCache);

            try
            {
                var serializeValue = Serializer.Serialize(value);
                await _cache.SetStringAsync(key, serializeValue, new DistributedCacheEntryOptions
                {
                    SlidingExpiration = TimeSpan.FromMinutes(optCache.SlidingExpirationMinutes),
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(optCache.AbsoluteExpirationMinutes),
                }, cancellationToken);

                _logger.Information("Caching completed successfully. {CacheKey}", new LogSource(nameof(RedisCache), nameof(SetAsync)), key);
                return;
            }
            catch(Exception ex)
            {
                _logger.Error("Caching failed. {CacheKey}", ex, new LogSource(nameof(RedisCache), nameof(SetAsync)), key);
                return;
            }
        }
    }
}
