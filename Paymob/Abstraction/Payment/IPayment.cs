using Paymob.Helpers;

namespace Paymob.Abstraction
{
    public interface IPayment
    {
        Task<string> GetPaymentUrlAsync(IPaymentSettings PaymentSettings);
    }
}
