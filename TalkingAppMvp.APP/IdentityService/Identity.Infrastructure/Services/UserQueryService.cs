using Microsoft.EntityFrameworkCore;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Providers;
using TalkingAppMvp.App.Shared.Infrastructure.Extension;
using TalkingAppMvp.APP.ContextService.Persistence;
using TalkingAppMvp.APP.Identity.Application.Interfaces;
using TalkingAppMvp.APP.Identity.Domain.Entities;

namespace TalkingAppMvp.APP.Identity.Infrastructure.Services;

public class UserQueryService : IUserQueryService
{
    private readonly BaseDatabaseContext _context;
    private readonly ILogSerilog<UserQueryService> _logger;

    public UserQueryService(
        BaseDatabaseContext context,
        ILogSerilog<UserQueryService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<PaginationResult<UserSearchDto>> SearchUsersAsync(
        UserSearchFilter filter,
        Pagination pagination,
        CancellationToken ct)
    {
        var logSource = new LogSource(nameof(UserQueryService), nameof(SearchUsersAsync));
        _logger.Information("Searching users with filters", logSource);

        var query = _context.Set<User>()
            .Include(u => u.Profile)
            .AsNoTracking()
            .Where(u => !u.IsDeleted);

        query = query
            .WhereIf(!string.IsNullOrWhiteSpace(filter.SearchTerm), u =>
                u.Username.Contains(filter.SearchTerm!) ||
                u.Email.Contains(filter.SearchTerm!) ||
                u.FirstName.Contains(filter.SearchTerm!) ||
                u.LastName.Contains(filter.SearchTerm!))
            .WhereIf(!string.IsNullOrWhiteSpace(filter.Email), u => u.Email.Contains(filter.Email!))
            .WhereIf(!string.IsNullOrWhiteSpace(filter.FirstName), u => u.FirstName.Contains(filter.FirstName!))
            .WhereIf(!string.IsNullOrWhiteSpace(filter.LastName), u => u.LastName.Contains(filter.LastName!))
            .WhereIf(!string.IsNullOrWhiteSpace(filter.Username), u => u.Username.Contains(filter.Username!))
            .WhereIf(filter.PlanId.HasValue, u => u.PlanId == filter.PlanId!.Value)
            .WhereIf(filter.IsActive.HasValue, u => u.IsActive == filter.IsActive!.Value)
            .WhereIf(filter.Gender.HasValue, u => u.Profile != null && u.Profile.Gender == filter.Gender!.Value);

        if (filter.MinAge.HasValue || filter.MaxAge.HasValue)
        {
            var today = DateTime.UtcNow;
            
            if (filter.MinAge.HasValue)
            {
                var maxBirthDate = today.AddYears(-filter.MinAge.Value);
                query = query.Where(u => u.Profile != null && u.Profile.DateOfBirth.HasValue && u.Profile.DateOfBirth <= maxBirthDate);
            }
            
            if (filter.MaxAge.HasValue)
            {
                var minBirthDate = today.AddYears(-filter.MaxAge.Value - 1);
                query = query.Where(u => u.Profile != null && u.Profile.DateOfBirth.HasValue && u.Profile.DateOfBirth >= minBirthDate);
            }
        }

        var result = await query.ToPaginatedListAsync(
            pagination,
            u => new UserSearchDto(
                u.Id,
                u.Username,
                u.Email,
                u.FirstName,
                u.LastName,
                u.PhoneNumber,
                u.PlanId,
                u.IsActive,
                u.CreatedAt,
                u.Profile != null && u.Profile.DateOfBirth.HasValue
                    ? (int)((DateTime.UtcNow - u.Profile.DateOfBirth.Value).TotalDays / 365.25)
                    : null,
                u.Profile != null ? u.Profile.Gender : null
            ),
            ct);

        return result;
    }
}
