namespace Paymob.Helpers.GeneralPaymentSettings
{
    public class PaymobSettings
    {
        public string ApiKey { get; set; } = string.Empty;
        public string SecretKey { get; set; } = string.Empty;
        public string PublicKey { get; set; } = string.Empty;
        public string AuthenticationRequest { get; set; } = string.Empty;
        public string OrderRegistrationAPI { get; set; } = string.Empty;
        public string PaymentKeyRequest { get; set; } = string.Empty;
        public string Currency { get; set; } = string.Empty;
        public string HMAC { get; set; } = string.Empty;
    }
}
