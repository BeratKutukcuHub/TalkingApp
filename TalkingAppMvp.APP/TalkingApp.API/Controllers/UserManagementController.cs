using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TalkingAppMvp.App.Shared.Application.Providers;
using TalkingAppMvp.App.Shared.Domain.Exceptions;
using TalkingAppMvp.APP.Identity.Application.Features.User.Queries_Commands;
using TalkingAppMvp.APP.Identity.Application.Interfaces;
using TalkingAppMvp.APP.TalkingApp.API.Extensions;
using TalkingAppMvp.APP.TalkingApp.API.RequestDtos.Identity;

namespace TalkingAppMvp.APP.TalkingApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class UserManagementController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IUserQueryService _userQueryService;

    public UserManagementController(
        IMediator mediator,
        IUserQueryService userQueryService)
    {
        _mediator = mediator;
        _userQueryService = userQueryService;
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetUserByIdQuery(id), cancellationToken);

        if (result == null)
        {
            var notFoundResponse = new ResponseType<object>
            {
                StatusCode = 404,
                Code = "USER_NOT_FOUND",
                Errors = new Dictionary<string, string> { { "User", "User not found" } }
            };
            return await this.ToDynamicResponse(notFoundResponse);
        }

        var response = new ResponseType<object>
        {
            StatusCode = 200,
            Code = "USER_FOUND",
            Datas = result
        };
        return await this.ToDynamicResponse(response);
    }

    [HttpPost("search")]
    public async Task<IActionResult> SearchUsers(
        [FromBody] SearchUsersRequest request,
        CancellationToken cancellationToken)
    {
        var filter = new UserSearchFilter(
            request.SearchTerm,
            request.MinAge,
            request.MaxAge,
            request.Gender,
            request.PlanId,
            request.Email,
            request.FirstName,
            request.LastName,
            request.Username,
            request.IsActive
        );

        var pagination = Pagination.PaginationRequest(request.PageNumber, request.PageSize);
        var result = await _userQueryService.SearchUsersAsync(filter, pagination, cancellationToken);

        return await this.ToDynamicResponse(new ResponseType<object>
        {
            StatusCode = 200,
            Code = "USERS_FOUND",
            Datas = result
        });
    }
}
