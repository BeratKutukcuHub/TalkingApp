using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TalkingAppMvp.App.Shared.Domain.Exceptions;
using TalkingAppMvp.APP.Identity.Application.Features.Role.Queries_Commands;
using TalkingAppMvp.APP.TalkingApp.API.Extensions;

namespace TalkingAppMvp.APP.TalkingApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class RoleManagementController : ControllerBase
{
    private readonly IMediator _mediator;

    public RoleManagementController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateRoleCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        var response = new ResponseType<object>
        {
            StatusCode = 201,
            Code = "ROLE_CREATED",
            Datas = result
        };
        return await this.ToDynamicResponse(response);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateRoleCommand command, CancellationToken cancellationToken)
    {
        if (id != command.RoleId)
        {
            var badRequestResponse = new ResponseType<object>
            {
                StatusCode = 400,
                Code = "INVALID_REQUEST",
                Errors = new Dictionary<string, string> { { "RoleId", "Route ID and command ID do not match" } }
            };
            return await this.ToDynamicResponse(badRequestResponse);
        }

        var result = await _mediator.Send(command, cancellationToken);
        var response = new ResponseType<object>
        {
            StatusCode = 200,
            Code = "ROLE_UPDATED",
            Datas = result
        };
        return await this.ToDynamicResponse(response);
    }

    [HttpPut("{id:guid}/activate")]
    public async Task<IActionResult> Activate([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new ActivateRoleCommand(id), cancellationToken);
        var response = new ResponseType<object>
        {
            StatusCode = 200,
            Code = "ROLE_ACTIVATED",
            Datas = result
        };
        return await this.ToDynamicResponse(response);
    }

    [HttpPut("{id:guid}/deactivate")]
    public async Task<IActionResult> Deactivate([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new DeactivateRoleCommand(id), cancellationToken);
        var response = new ResponseType<object>
        {
            StatusCode = 200,
            Code = "ROLE_DEACTIVATED",
            Datas = result
        };
        return await this.ToDynamicResponse(response);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetRoleByIdQuery(id), cancellationToken);

        if (result == null)
        {
            var notFoundResponse = new ResponseType<object>
            {
                StatusCode = 404,
                Code = "ROLE_NOT_FOUND",
                Errors = new Dictionary<string, string> { { "Role", "Role not found" } }
            };
            return await this.ToDynamicResponse(notFoundResponse);
        }

        var response = new ResponseType<object>
        {
            StatusCode = 200,
            Code = "ROLE_FOUND",
            Datas = result
        };
        return await this.ToDynamicResponse(response);
    }

    [HttpGet("name/{name}")]
    public async Task<IActionResult> GetByName([FromRoute] string name, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetRoleByNameQuery(name), cancellationToken);

        if (result == null)
        {
            var notFoundResponse = new ResponseType<object>
            {
                StatusCode = 404,
                Code = "ROLE_NOT_FOUND",
                Errors = new Dictionary<string, string> { { "Role", "Role not found" } }
            };
            return await this.ToDynamicResponse(notFoundResponse);
        }

        var response = new ResponseType<object>
        {
            StatusCode = 200,
            Code = "ROLE_FOUND",
            Datas = result
        };
        return await this.ToDynamicResponse(response);
    }

    [HttpPost("assign")]
    public async Task<IActionResult> AssignRoleToUser([FromBody] AssignRoleToUserCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        var response = new ResponseType<object>
        {
            StatusCode = 200,
            Code = "ROLE_ASSIGNED",
            Datas = result
        };
        return await this.ToDynamicResponse(response);
    }

    [HttpPost("remove")]
    public async Task<IActionResult> RemoveRoleFromUser([FromBody] RemoveRoleFromUserCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        var response = new ResponseType<object>
        {
            StatusCode = 200,
            Code = "ROLE_REMOVED",
            Datas = result
        };
        return await this.ToDynamicResponse(response);
    }

    [HttpGet("user/{userId:guid}")]
    public async Task<IActionResult> GetUserRoles([FromRoute] Guid userId, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetUserRolesQuery(userId), cancellationToken);
        var response = new ResponseType<object>
        {
            StatusCode = 200,
            Code = "USER_ROLES_FOUND",
            Datas = result
        };
        return await this.ToDynamicResponse(response);
    }
}
