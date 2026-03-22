using Microsoft.AspNetCore.Mvc;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Domain.Exceptions;

namespace TalkingAppMvp.APP.TalkingApp.API.Extensions;

public static class ResponseExtension
{
    public static Task<IActionResult> ToDynamicResponse<T>(this ControllerBase controller, ResponseType<T> responseType)
    where T : class
    {
        return Task.FromResult<IActionResult>(controller.StatusCode((int)responseType.StatusCode, new
        {
            Code = responseType.Code,
            Errors = responseType.Errors,
            Datas = responseType.Datas,
            ResponseTime = DateTime.UtcNow,
        }));
    }
}
