using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using TalkingAppMvp.App.Shared.Application.Interfaces;

namespace TalkingAppMvp.App.Shared.Infrastructure.Concrete
{
    public sealed class CurrentUser : ICurrentUser
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private ClaimsPrincipal? User => _httpContextAccessor?.HttpContext?.User;
        private IDictionary<object, object?>? HeaderItem => _httpContextAccessor?.HttpContext?.Items;
        
        private Guid GetGuid(string? val) => 
            Guid.TryParse(val, out var id) ? id : Guid.Empty;

        public bool IsAuthenticated => User?.Identity?.IsAuthenticated ?? false;
        
        public Guid Id => IsAuthenticated 
            ? GetGuid(User?.FindFirst(x => x.Type == ClaimTypes.NameIdentifier)?.Value)
            : Guid.Empty;
        
        public string Email => User?.FindFirst(x => x.Type == ClaimTypes.Email)?.Value ?? string.Empty;
        
        public string Username => User?.FindFirst(x => x.Type == ClaimTypes.Name)?.Value ?? string.Empty;
        
        public string PhoneNumber => User?.FindFirst(x => x.Type == ClaimTypes.MobilePhone)?.Value ?? string.Empty;
        
        public Guid PlanId => IsAuthenticated 
            ? GetGuid(User?.FindFirst(x => x.Type == "PlanId")?.Value)
            : Guid.Empty;
        
        public List<string> Roles => User?.FindAll(x => x.Type == ClaimTypes.Role)
            .Select(c => c.Value)
            .ToList() ?? new List<string>();
        
        public Guid CorrelationId => Guid.TryParse(HeaderItem?["CorrelationId"]?.ToString(), out var id)
            ? id
            : Guid.NewGuid();
        
        public string IpAddress => _httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString() ?? string.Empty;
        
        public string UserAgent => _httpContextAccessor.HttpContext?.Request.Headers["User-Agent"].ToString() ?? string.Empty;

        public CurrentUser(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }
    }
}