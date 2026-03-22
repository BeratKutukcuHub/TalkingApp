using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using TalkingAppMvp.App.Shared.Domain.Exceptions;
using TalkingAppMvp.APP.Identity.Application.Features.Profile.Queries_Commands;
using TalkingAppMvp.APP.TalkingApp.API.Extensions;

namespace TalkingAppMvp.APP.TalkingApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProfileController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProfileController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProfileCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        var response = new ResponseType<object>
        {
            StatusCode = 201,
            Code = "PROFILE_CREATED",
            Datas = result
        };
        return await this.ToDynamicResponse(response);
    }

    [HttpPut("{userId:guid}")]
    [EnableRateLimiting("ProfileUpdatePolicy")]
    public async Task<IActionResult> Update([FromRoute] Guid userId, [FromBody] UpdateProfileCommand command, CancellationToken cancellationToken)
    {
        if (userId != command.UserId)
        {
            var badRequestResponse = new ResponseType<object>
            {
                StatusCode = 400,
                Code = "INVALID_REQUEST",
                Errors = new Dictionary<string, string> { { "UserId", "Route userId and command userId do not match" } }
            };
            return await this.ToDynamicResponse(badRequestResponse);
        }

        var result = await _mediator.Send(command, cancellationToken);
        var response = new ResponseType<object>
        {
            StatusCode = 200,
            Code = "PROFILE_UPDATED",
            Datas = result
        };
        return await this.ToDynamicResponse(response);
    }

    [HttpGet("user/{userId:guid}")]
    public async Task<IActionResult> GetByUserId([FromRoute] Guid userId, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetProfileByUserIdQuery(userId), cancellationToken);

        if (result == null)
        {
            var notFoundResponse = new ResponseType<object>
            {
                StatusCode = 404,
                Code = "PROFILE_NOT_FOUND",
                Errors = new Dictionary<string, string> { { "Profile", "Profile not found" } }
            };
            return await this.ToDynamicResponse(notFoundResponse);
        }

        var response = new ResponseType<object>
        {
            StatusCode = 200,
            Code = "PROFILE_FOUND",
            Datas = result
        };
        return await this.ToDynamicResponse(response);
    }
}
