using TalkingAppMvp.App.Shared.Domain;
using TalkingAppMvp.App.Shared.Domain.Exceptions;

namespace TalkingAppMvp.APP.Report.Domain.Exceptions;

public class TemplateRenderException : BaseException
{
    public TemplateRenderException(string templateName, string className, string methodName)
        : base(
            $"Failed to render template: {templateName}",
            new ResponseType<object>
            {
                StatusCode = 500,
                Code = "TEMPLATE_RENDER_ERROR",
                Errors = new Dictionary<string, string>
                {
                    { "Template", $"Failed to render template: {templateName}" }
                }
            },
            className,
            methodName)
    {
    }
}
