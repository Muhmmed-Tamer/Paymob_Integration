using Microsoft.Extensions.Options;
using Paymob.Abstraction.Payment.RequiredPaymentData;
using Paymob.Helpers;
using Paymob.Helpers.GeneralPaymentSettings;

namespace Paymob.Abstraction.Payment
{
    public class Payment : RequiredPayment, IPayment
    {
        private readonly IRequirePayment RequirePayment;
        public Payment(IOptions<PaymobSettings> PaymobSettings, HttpClient Client, IRequirePayment RequirePayment) : base(PaymobSettings, Client)
        {
            this.RequirePayment = RequirePayment;
        }

        public async Task<string> GetPaymentUrlAsync(IPaymentSettings PaymentSettings)
        {
            try
            {
                string PaymentToken = await RequirePayment.GetPaymentTokenAsync(PaymentSettings);
                string PaymentUrl = $"{PaymentSettings.IFrameUrl}{PaymentToken}";
                return PaymentUrl;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}
