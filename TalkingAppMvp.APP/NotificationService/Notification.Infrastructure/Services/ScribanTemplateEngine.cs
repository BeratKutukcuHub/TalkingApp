using Microsoft.AspNetCore.Hosting;
using Scriban;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Notification.Application.Interfaces;
using TalkingAppMvp.APP.Notification.Domain.Exceptions;

namespace TalkingAppMvp.APP.Notification.Infrastructure.Services;

public class ScribanTemplateEngine : ITemplateEngine
{
    private readonly IWebHostEnvironment _environment;
    private readonly ILogSerilog<ScribanTemplateEngine> _logger;
    private readonly Dictionary<string, Template> _templateCache;

    public ScribanTemplateEngine(IWebHostEnvironment environment, ILogSerilog<ScribanTemplateEngine> logger)
    {
        _environment = environment;
        _logger = logger;
        _templateCache = new Dictionary<string, Template>();
    }

    public async Task<string> RenderTemplateAsync(
        string templateName,
        object model,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (!_templateCache.ContainsKey(templateName))
            {
                var templatePath = Path.Combine(
                    _environment.ContentRootPath,
                    "NotificationService",
                    "Notification.Infrastructure",
                    "Templates",
                    $"{templateName}.html");

                if (!File.Exists(templatePath))
                {
                    var logSource = new LogSource(nameof(ScribanTemplateEngine), nameof(RenderTemplateAsync));
                    _logger.Error("Template file not found: {TemplatePath}", null, logSource, templatePath);
                    throw new TemplateRenderException(nameof(ScribanTemplateEngine), nameof(RenderTemplateAsync), templateName);
                }

                var templateContent = await File.ReadAllTextAsync(templatePath, cancellationToken);
                var template = Template.Parse(templateContent);

                if (template.HasErrors)
                {
                    var logSource = new LogSource(nameof(ScribanTemplateEngine), nameof(RenderTemplateAsync));
                    _logger.Error("Template parsing errors: {Errors}", null, logSource, string.Join(", ", template.Messages));
                    throw new TemplateRenderException(nameof(ScribanTemplateEngine), nameof(RenderTemplateAsync), templateName);
                }

                _templateCache[templateName] = template;
            }

            var result = await _templateCache[templateName].RenderAsync(model);
            return result;
        }
        catch (TemplateRenderException)
        {
            throw;
        }
        catch (Exception ex)
        {
            var logSource = new LogSource(nameof(ScribanTemplateEngine), nameof(RenderTemplateAsync));
            _logger.Error("Failed to render template {TemplateName}", ex, logSource, templateName);
            throw new TemplateRenderException(nameof(ScribanTemplateEngine), nameof(RenderTemplateAsync), templateName);
        }
    }
}
