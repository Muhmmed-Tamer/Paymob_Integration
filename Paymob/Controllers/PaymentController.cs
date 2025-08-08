using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Paymob.Abstraction;
using Paymob.Helpers.GeneralPaymentSettings;
using Paymob.Helpers.OnlinePaymentCardSettings;
using System.Security.Cryptography;
using System.Text;

namespace Paymob.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PaymentController : ControllerBase
    {
        private readonly IPayment PaymentService;
        private readonly OnlineCardSettings OnlineCardSettings;
        private readonly PaymobSettings PaymobSettings;
        public PaymentController(IPayment Payment, IOptions<OnlineCardSettings> OnlineCardSettings, IOptions<PaymobSettings> PaymobSettings)
        {
            this.PaymentService = Payment;
            this.OnlineCardSettings = OnlineCardSettings.Value;
            this.PaymobSettings = PaymobSettings.Value;
        }
        [HttpGet("Payment-OnlineCard")]
        public async Task<IActionResult> OnlineCardPayment()
        {
            OnlineCardSettings onlineCardSettings = new OnlineCardSettings()
            {
                IntegrationId = OnlineCardSettings.IntegrationId,
                IFrameUrl = OnlineCardSettings.IFrameUrl
            };

            string RedirectUrl = await PaymentService.GetPaymentUrlAsync(onlineCardSettings);
            if (string.IsNullOrEmpty(RedirectUrl))
            {
                return BadRequest("Payment processing failed.");
            }
            return Ok(RedirectUrl);
        }
        [HttpGet("CallbackPayment")]
        public IActionResult CallbackPayment()
        {

            try
            {
                var Query = Request.Query;
                string[] CheckedData = {
                    "amount_cents","created_at","currency","error_occured","has_parent_transaction",
                    "id","integration_id","is_3d_secure","is_auth","is_capture","is_refunded","is_standalone_payment",
                    "is_voided","order","owner","pending","source_data.pan","source_data.sub_type","source_data.type","success"
                };
                var Signature = new StringBuilder();
                foreach (var item in CheckedData)
                {
                    if (Query.TryGetValue(item, out var Value))
                    {
                        Signature.Append(Value);
                    }
                }
                string ReceivedHMAC = Query["hmac"]!;
                using var HMAC = new HMACSHA512(Encoding.UTF8.GetBytes(PaymobSettings.HMAC));
                var computedHash = HMAC.ComputeHash(Encoding.UTF8.GetBytes(Signature.ToString()));
                var RealHMAC = BitConverter.ToString(computedHash).Replace("-", "").ToLower();
                if (RealHMAC != ReceivedHMAC)
                {
                    return BadRequest("");
                }
                return Ok(Query["success"]);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error processing callback");
            }
        }
    }
}
