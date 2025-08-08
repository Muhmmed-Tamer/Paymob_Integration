
using Microsoft.Extensions.Options;
using Paymob.Abstraction.Enums;
using Paymob.Helpers;
using Paymob.Helpers.GeneralPaymentSettings;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text.Json;

namespace Paymob.Abstraction.Payment.RequiredPaymentData
{
    public class RequiredPayment : IRequirePayment
    {
        private readonly HttpClient Client;
        private readonly PaymobSettings PaymobSettings;
        public RequiredPayment(IOptions<PaymobSettings> PaymobSettings, HttpClient Client)
        {
            this.PaymobSettings = PaymobSettings.Value;
            this.Client = Client;
        }
        public async Task<string> GetAuthenticationTokenAsync()
        {
            try
            {
                var AuthenticationPayLoad = new { api_key = PaymobSettings.ApiKey };
                var MessageRequest = new HttpRequestMessage(HttpMethod.Post, PaymobSettings.AuthenticationRequest);
                MessageRequest.Content = JsonContent.Create(AuthenticationPayLoad);

                var AuthenticationResponse = await Client.SendAsync(MessageRequest);
                if (!AuthenticationResponse.IsSuccessStatusCode)
                {
                    throw new Exception($"Some Thing Is Error");
                }
                var ResponseContent = await AuthenticationResponse.Content.ReadAsStringAsync();
                var AllResult = JsonDocument.Parse(ResponseContent);
                return AllResult.RootElement.GetProperty("token").GetString()!;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        public async Task<int> GetPaymentIdAsync(IPaymentSettings PaymentSettings)
        {
            try
            {
                string AuthenticationToken = await GetAuthenticationTokenAsync();
                if (string.IsNullOrEmpty(AuthenticationToken))
                {
                    return (int)AuthenticationTokenStatus.Failed;
                }
                var RequestMessage = new HttpRequestMessage(HttpMethod.Post, PaymobSettings.OrderRegistrationAPI);
                RequestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", AuthenticationToken);
                RequestMessage.Content = JsonContent.Create(GeneratePaymentRequest(PaymentSettings));

                var ResponseMessage = await Client.SendAsync(RequestMessage);
                if (!ResponseMessage.IsSuccessStatusCode)
                {
                    return (int)AuthenticationTokenStatus.Failed;
                }
                var ResponseContent = await ResponseMessage.Content.ReadAsStringAsync();
                var Result = JsonDocument.Parse(ResponseContent);
                Result.RootElement.TryGetProperty("id", out JsonElement PaymentIdElement);
                int PaymentId = PaymentIdElement.GetInt32();
                return PaymentId;
            }
            catch (Exception ex)
            {
                return -1;
            }
        }
        public async Task<string> GetPaymentTokenAsync(IPaymentSettings PaymentSettings)
        {
            try
            {
                string AuthenticationToken = await GetAuthenticationTokenAsync();
                int PaymentId = await GetPaymentIdAsync(PaymentSettings);


                if (PaymentId == (int)AuthenticationTokenStatus.Failed)
                {
                    return "Error: Invalid Payment ID";
                }

                var PaymentKeyPayload = new
                {
                    auth_token = AuthenticationToken,
                    amount_cents = 6000,
                    expiration = 3600,
                    order_id = PaymentId,
                    billing_data = new
                    {
                        apartment = "803",
                        email = "test@example.com",
                        floor = "1",
                        first_name = "John",
                        street = "Test Street",
                        building = "123",
                        phone_number = "+201000000000",
                        postal_code = "12345",
                        city = "Cairo",
                        country = "EG",
                        last_name = "Doe",
                        state = "Cairo"
                    },
                    currency = "EGP",
                    integration_id = PaymentSettings.IntegrationId
                };

                var MessageRequest = new HttpRequestMessage(HttpMethod.Post, PaymobSettings.PaymentKeyRequest);
                MessageRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", AuthenticationToken);
                MessageRequest.Content = JsonContent.Create(PaymentKeyPayload);

                var Response = await Client.SendAsync(MessageRequest);
                var Content = await Response.Content.ReadAsStringAsync();


                if (!Response.IsSuccessStatusCode)
                {
                    return $"Payment Key Error: {Content}";
                }

                var Result = JsonDocument.Parse(Content);
                string PaymentToken = Result.RootElement.GetProperty("token").GetString()!;
                return PaymentToken;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        private object GeneratePaymentRequest(IPaymentSettings PaymentSettings)
        {
            try
            {
                var PayLoad = new
                {
                    amount_cents = 6000,
                    currency = PaymobSettings.Currency,
                    payment_methods = new[] { PaymentSettings.IntegrationId.ToString() },
                    special_reference = GenerateSpecialReference().ToString()
                };
                return PayLoad;
            }
            catch (Exception ex)
            {
                return new { Error = ex.Message };
            }
        }
        private int GenerateSpecialReference()
        {
            try
            {
                int SpecialReference = RandomNumberGenerator.GetInt32(100_000, 999_999_999);
                return SpecialReference;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error generating special reference: {ex.Message}");
            }
        }
    }
}
