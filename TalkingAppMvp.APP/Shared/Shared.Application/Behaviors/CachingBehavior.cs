using MediatR;
using TalkingAppMvp.App.Shared.Application.Interfaces;

namespace TalkingAppMvp.App.Shared.Application.Behaviors;

public class CachingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IRedisCache _cache;

    public CachingBehavior(IRedisCache cache)
    {
        _cache = cache;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (request is not ICacheableQuery cacheableQuery)
        {
            return await next();
        }

        var cacheKey = cacheableQuery.CacheKey;

        var cachedResponse = await _cache.GetAsync<TResponse>(cacheKey, cancellationToken);

        if (cachedResponse != null)
        {
            return cachedResponse;
        }

        var response = await next();

        if (response != null)
        {
            await _cache.SetAsync(
                cacheKey,
                response,
                opt => new CacheOptions(
                    cacheableQuery.AbsoluteExpirationMinutes,
                    cacheableQuery.SlidingExpirationMinutes),
                cancellationToken);
        }

        return response;
    }
}
