namespace Paymob.Helpers.OnlinePaymentCardSettings
{
    public class OnlineCardSettings : IPaymentSettings
    {
        public string IntegrationId { get; set; } = string.Empty;
        public string IFrameUrl { get; set; } = string.Empty;
    }
}
