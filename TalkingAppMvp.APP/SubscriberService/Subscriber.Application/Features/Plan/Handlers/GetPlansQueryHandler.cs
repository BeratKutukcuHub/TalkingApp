using AutoMapper;
using Microsoft.Extensions.Caching.Memory;
using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Subscriber.Application.Features.Plan.Queries_Commands;
using TalkingAppMvp.APP.Subscriber.Application.Features.Plan.Responses;
using TalkingAppMvp.APP.Subscriber.Application.Interfaces;

namespace TalkingAppMvp.APP.Subscriber.Application.Features.Plan.Handlers;

public class GetPlansQueryHandler : BaseHandler<GetPlansQuery, GetPlansResponse, GetPlansQueryHandler>
{
    private readonly IPlanService _planService;
    private readonly IMapper _mapper;
    private readonly IMemoryCache _cache;
    private const string CacheKey = "active_plans";
    private static readonly TimeSpan CacheExpiration = TimeSpan.FromMinutes(30);

    public GetPlansQueryHandler(
        IServiceContext context,
        IPlanService planService,
        IMapper mapper,
        IMemoryCache cache)
        : base(context)
    {
        _planService = planService;
        _mapper = mapper;
        _cache = cache;
    }

    public override async Task<GetPlansResponse> Handle(GetPlansQuery request, CancellationToken cancellationToken)
    {
        if (_cache.TryGetValue(CacheKey, out GetPlansResponse? cachedResponse) && cachedResponse != null)
        {
            return cachedResponse;
        }

        var plans = await _planService.GetActivePlansAsync(cancellationToken);
        var planResponses = _mapper.Map<List<PlanResponse>>(plans);
        
        var response = new GetPlansResponse(planResponses);
        
        _cache.Set(CacheKey, response, CacheExpiration);
        
        return response;
    }
}