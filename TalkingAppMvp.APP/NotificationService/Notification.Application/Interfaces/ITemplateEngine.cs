namespace TalkingAppMvp.APP.Notification.Application.Interfaces;

public interface ITemplateEngine
{
    Task<string> RenderTemplateAsync(
        string templateName,
        object model,
        CancellationToken cancellationToken = default);
}
