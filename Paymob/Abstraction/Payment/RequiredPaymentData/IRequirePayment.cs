using Paymob.Helpers;

namespace Paymob.Abstraction.Payment.RequiredPaymentData
{
    public interface IRequirePayment
    {
        Task<string> GetAuthenticationTokenAsync();
        Task<int> GetPaymentIdAsync(IPaymentSettings PaymentSettings);
        Task<string> GetPaymentTokenAsync(IPaymentSettings PaymentSettings);
    }
}
