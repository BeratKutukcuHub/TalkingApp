using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using TalkingAppMvp.App.Shared.Domain.Exceptions;
using TalkingAppMvp.APP.Identity.Application.Features.User.Queries_Commands;
using TalkingAppMvp.APP.TalkingApp.API.Extensions;

namespace TalkingAppMvp.APP.TalkingApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IMediator _mediator;

    public UserController(IMediator mediator)
    {
        _mediator = mediator;
    }


    [HttpPost("register")]
    [AllowAnonymous]
    [EnableRateLimiting("RegisterPolicy")]
    public async Task<IActionResult> Register([FromBody] RegisterUserCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        var response = new ResponseType<object>
        {
            StatusCode = 201,
            Code = "USER_REGISTERED",
            Datas = result
        };
        return await this.ToDynamicResponse(response);
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting("AuthPolicy")]
    public async Task<IActionResult> Login([FromBody] LoginUserCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        var response = new ResponseType<object>
        {
            StatusCode = 200,
            Code = "LOGIN_SUCCESS",
            Datas = result
        };
        return await this.ToDynamicResponse(response);
    }

    [HttpPost("refresh-token")]
    [AllowAnonymous]
    [EnableRateLimiting("AuthPolicy")]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        var response = new ResponseType<object>
        {
            StatusCode = 200,
            Code = "TOKEN_REFRESHED",
            Datas = result
        };
        return await this.ToDynamicResponse(response);
    }
}
