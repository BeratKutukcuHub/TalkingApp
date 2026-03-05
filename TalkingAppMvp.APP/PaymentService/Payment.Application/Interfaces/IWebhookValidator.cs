namespace TalkingAppMvp.APP.Payment.Application.Interfaces;

public interface IWebhookValidator
{
    Task<bool> ValidateWebhookTokenAsync(string token, CancellationToken cancellationToken);
    Task<WebhookPaymentResult> ParseWebhookDataAsync(string token, CancellationToken cancellationToken);
}

public class WebhookPaymentResult
{
    public string ConversationId { get; set; } = string.Empty;
    public bool IsSuccess { get; set; }
    public string? IyzicoPaymentId { get; set; }
    public string? IyzicoTransactionId { get; set; }
    public string RawResponse { get; set; } = string.Empty;
    public Guid OrderId { get; set; }
    public Guid UserId { get; set; }
    public Guid PlanId { get; set; }
    public decimal Amount { get; set; }
}





