namespace Paymob.Helpers
{
    public interface IPaymentSettings
    {
        public string IntegrationId { get; set; }
        public string IFrameUrl { get; set; }
    }
}
