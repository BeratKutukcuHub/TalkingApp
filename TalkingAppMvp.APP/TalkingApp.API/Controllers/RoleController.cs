using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TalkingAppMvp.App.Shared.Domain.Exceptions;
using TalkingAppMvp.APP.Identity.Application.Features.Role.Queries_Commands;
using TalkingAppMvp.APP.TalkingApp.API.Extensions;

namespace TalkingAppMvp.APP.TalkingApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoleController : ControllerBase
{
    private readonly IMediator _mediator;

    public RoleController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("active")]
    [AllowAnonymous]
    public async Task<IActionResult> GetAllActive(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetAllActiveRolesQuery(), cancellationToken);
        var response = new ResponseType<object>
        {
            StatusCode = 200,
            Code = "ROLES_FOUND",
            Datas = result
        };
        return await this.ToDynamicResponse(response);
    }
}
