using TalkingAppMvp.App.Shared.Domain.Exceptions;

namespace TalkingAppMvp.APP.Notification.Domain.Exceptions;

public class TemplateRenderException : BaseException
{
    public TemplateRenderException(string className, string methodName, string templateName)
        : base($"Template rendering failed in {className}.{methodName} for template: {templateName}",
            new ResponseType<object>
            {
                StatusCode = 500,
                Code = "TEMPLATE_RENDER_FAILED"
            }, className, methodName)
    {
    }
}
