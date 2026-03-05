using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TalkingAppMvp.App.Shared.Domain.Exceptions;
using TalkingAppMvp.APP.Identity.Application.Features.User.Queries_Commands;
using TalkingAppMvp.APP.TalkingApp.API.Extensions;

namespace TalkingAppMvp.APP.TalkingApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class UserManagementController : ControllerBase
{
    private readonly IMediator _mediator;

    public UserManagementController(IMediator mediator)
    {
        _mediator = mediator;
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
}
