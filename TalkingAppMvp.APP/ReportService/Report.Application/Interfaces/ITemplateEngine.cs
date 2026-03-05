namespace TalkingAppMvp.APP.Report.Application.Interfaces;

public interface ITemplateEngine
{
    Task<string> RenderAsync(string templateName, object model, CancellationToken cancellationToken);
}




