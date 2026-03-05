namespace TalkingAppMvp.APP.Order.Application.Interfaces;

public interface IPaymentGatewayService
{
    Task<(bool Success, string PaymentUrl, string ErrorMessage)> InitializePaymentAsync(
        string conversationId,
        decimal price,
        string planName,
        string planDescription,
        string buyerName,
        string buyerSurname,
        string buyerEmail,
        string buyerPhone,
        string buyerAddress,
        string buyerCity,
        string buyerCountry,
        CancellationToken cancellationToken);
}
