using Microsoft.Extensions.Options;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Order.Application.Interfaces;
using TalkingAppMvp.APP.Order.Infrastructure.Configuration;
using System.Text;

namespace TalkingAppMvp.APP.Order.Infrastructure.Services;

public class IyzicoPaymentGatewayService : IPaymentGatewayService
{
    private readonly IyzicoSettings _settings;
    private readonly HttpClient _httpClient;
    private readonly ILogSerilog<IyzicoPaymentGatewayService> _logger;
    private readonly ICurrentUser _currentUser;

    public IyzicoPaymentGatewayService(
        IOptions<IyzicoSettings> settings,
        HttpClient httpClient,
        ILogSerilog<IyzicoPaymentGatewayService> logger,
        ICurrentUser currentUser)
    {
        _settings = settings.Value;
        _httpClient = httpClient;
        _logger = logger;
        _currentUser = currentUser;
    }

    public async Task<(bool Success, string PaymentUrl, string ErrorMessage)> InitializePaymentAsync(
        string conversationId,
        decimal price,
        string planName,
        string planDescription,
        string buyerName,
        string buyerSurname,
        string buyerEmail,
        string buyerAddress,
        string buyerCity,
        string buyerCountry,
        CancellationToken cancellationToken)
    {
        var logSource = new LogSource(nameof(IyzicoPaymentGatewayService), nameof(InitializePaymentAsync));

        try
        {
            var request = new
            {
                locale = "tr",
                conversationId,
                price = price.ToString("F2"),
                paidPrice = price.ToString("F2"),
                currency = "TRY",
                basketId = conversationId,
                paymentGroup = "PRODUCT",
                callbackUrl = _settings.CallbackUrl,
                enabledInstallments = new[] { 1 },
                buyer = new
                {
                    id = conversationId,
                    name = buyerName,
                    surname = buyerSurname,
                    gsmNumber = _currentUser.PhoneNumber,
                    email = buyerEmail,
                    identityNumber = "11111111111",
                    registrationAddress = buyerAddress,
                    ip = _currentUser.IpAddress,
                    city = buyerCity,
                    country = buyerCountry
                },
                shippingAddress = new
                {
                    contactName = $"{buyerName} {buyerSurname}",
                    city = buyerCity,
                    country = buyerCountry,
                    address = buyerAddress
                },
                billingAddress = new
                {
                    contactName = $"{buyerName} {buyerSurname}",
                    city = buyerCity,
                    country = buyerCountry,
                    address = buyerAddress
                },
                basketItems = new[]
                {
                    new
                    {
                        id = conversationId,
                        name = planName,
                        category1 = "Subscription",
                        itemType = "VIRTUAL",
                        price = price.ToString("F2")
                    }
                }
            };

            var jsonRequest = Serializer.Serialize(request);
            var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");
            
            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("Authorization", GenerateAuthorizationHeader(jsonRequest));
            _httpClient.DefaultRequestHeaders.Add("x-iyzi-rnd", Guid.NewGuid().ToString());

            var response = await _httpClient.PostAsync($"{_settings.BaseUrl}/payment/iyzipos/checkoutform/initialize/auth/ecom", content, cancellationToken);
            var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);
            var result = Serializer.Deserialize<IyzicoResponse>(responseContent);

            if (result?.Status == "success" && !string.IsNullOrEmpty(result.PaymentPageUrl))
            {
                return (true, result.PaymentPageUrl, string.Empty);
            }

            var errorMessage = result?.ErrorMessage ?? "Unknown error from Iyzico";
            _logger.Warning("Iyzico payment initialization failed: {ErrorMessage}", logSource, errorMessage);
            return (false, string.Empty, errorMessage);
        }
        catch (Exception ex)
        {
            _logger.Error("Iyzico payment initialization exception: {Message}", ex, logSource, ex.Message);
            return (false, string.Empty, ex.Message);
        }
    }

    private string GenerateAuthorizationHeader(string requestBody)
    {
        var randomKey = Guid.NewGuid().ToString();
        var authString = $"apiKey:{_settings.ApiKey}&randomKey:{randomKey}&signature:{GenerateSignature(requestBody, randomKey)}";
        var authBytes = Encoding.UTF8.GetBytes(authString);
        return $"IYZWSv2 {Convert.ToBase64String(authBytes)}";
    }

    private string GenerateSignature(string requestBody, string randomKey)
    {
        var dataToSign = $"{_settings.ApiKey}{randomKey}{_settings.SecretKey}{requestBody}";
        using var sha1 = System.Security.Cryptography.SHA1.Create();
        var hashBytes = sha1.ComputeHash(Encoding.UTF8.GetBytes(dataToSign));
        return Convert.ToBase64String(hashBytes);
    }

    private class IyzicoResponse
    {
        public string? Status { get; set; }
        public string? PaymentPageUrl { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
