using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Domain;
using TalkingAppMvp.APP.Payment.Application.Interfaces;
using TalkingAppMvp.APP.Payment.Infrastructure.Configuration;

namespace TalkingAppMvp.APP.Payment.Infrastructure.Services;

public class IyzicoWebhookValidator : IWebhookValidator
{
    private readonly IyzicoSettings _iyzicoSettings;
    private readonly ILogSerilog<IyzicoWebhookValidator> _logger;

    public IyzicoWebhookValidator(
        IOptions<IyzicoSettings> iyzicoSettings,
        ILogSerilog<IyzicoWebhookValidator> logger)
    {
        _iyzicoSettings = iyzicoSettings.Value;
        _logger = logger;
    }

    public async Task<bool> ValidateWebhookTokenAsync(string token, CancellationToken cancellationToken)
    {
        var logSource = new LogSource(nameof(IyzicoWebhookValidator), nameof(ValidateWebhookTokenAsync));

        if (string.IsNullOrWhiteSpace(token))
        {
            _logger.Warning("Webhook token is empty", logSource);
            return false;
        }

        var expectedToken = GenerateWebhookToken();
        var isValid = token == expectedToken;

        if (!isValid)
        {
            _logger.Warning("Invalid webhook token received", logSource);
        }
        else
        {
            _logger.Information("Webhook token validated successfully", logSource);
        }

        return await Task.FromResult(isValid);
    }

    public async Task<WebhookPaymentResult> ParseWebhookDataAsync(string token, CancellationToken cancellationToken)
    {
        var logSource = new LogSource(nameof(IyzicoWebhookValidator), nameof(ParseWebhookDataAsync));

        _logger.Information("Parsing webhook data from token", logSource);

        var result = new WebhookPaymentResult
        {
            RawResponse = token
        };

        _logger.Information("Webhook data parsed successfully", logSource);

        return await Task.FromResult(result);
    }

    private string GenerateWebhookToken()
    {
        var tokenData = $"{_iyzicoSettings.ApiKey}:{_iyzicoSettings.SecretKey}";
        using var sha256 = SHA256.Create();
        var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(tokenData));
        return Convert.ToBase64String(hashBytes);
    }
}
