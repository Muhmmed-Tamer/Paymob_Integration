namespace Paymob
{
    public class PaymentCallbackDto
    {
        #region Old
        //[FromQuery(Name = "amount_cents")]//1
        //public string? AmountCents { get; set; }
        //[FromQuery(Name = "created_at")]//2
        //public string? CreatedAt { get; set; }
        //[FromQuery(Name = "currency")]//3
        //public string? Currency { get; set; }
        //[FromQuery(Name = "error_occured")]//4
        //public string? ErrorOccurred { get; set; }
        //[FromQuery(Name = "has_parent_transaction")]//5
        //public string? ParentTransaction { get; set; }

        //[FromQuery(Name = "id")]//6
        //public string? TransactionId { get; set; }

        //[FromQuery(Name = "integration_id")]//7
        //public string? IntegrationId { get; set; }
        //[FromQuery(Name = "is_3d_secure")]//8
        //public string? Is3dSecure { get; set; }

        //[FromQuery(Name = "is_auth")]//9
        //public string? IsAuthentication { get; set; }
        //[FromQuery(Name = "is_refunded")]//10
        //public string IsRefunded { get; set; }
        //[FromQuery(Name = "is_standalone_payment")]//11
        //public string? IsStandalonePayment { get; set; }

        //[FromQuery(Name = "is_voided")]//12
        //public string? IsVoided { get; set; }


        //[FromQuery(Name = "order")]//13
        //public string? OrderId { get; set; }

        //[FromQuery(Name = "owner")]//14
        //public string? Owner { get; set; }
        //[FromQuery(Name = "pending")]//15
        //public string? Pending { get; set; }

        //[FromQuery(Name = "success")]//19
        //public string? Success { get; set; }

        //[FromQuery(Name = "source_data_type")]
        //public string? SourceDataType { get; set; }//18       

        //[FromQuery(Name = "txn_response_code")]
        //public string? TransactionResponseCode { get; set; }

        //[FromQuery(Name = "data_message")]
        //public string? DataMessage { get; set; }
        //[FromQuery(Name = "is_refund")]
        //public string? IsRefund { get; set; }

        //[FromQuery(Name = "profile_id")]
        //public string? ProfileId { get; set; }

        //[FromQuery(Name = "hmac")]
        //public string? Hmac { get; set; }

        //[FromQuery(Name = "is_capture")]//10
        //public string? IsCapture { get; set; }

        //[FromQuery(Name = "is_void")]
        //public string? IsVoid { get; set; }

        //[FromQuery(Name = "source_data_sub_type")]//18
        //public string? SourceDataSubType { get; set; }
        //[FromQuery(Name = "source_data_pan")]//17
        //public string SourceDataPan { get; set; }

        #region Test
        ////Muhmmed Tamer Muhmmed Younis Elshnawy
        //[FromQuery(Name = "merchant_order_id")]
        //public string? MerchantOrderId { get; set; }

        //[FromQuery(Name = "merchant_id")]
        //public string? MerchantId { get; set; }

        //// Helper properties for easier validation
        //public bool IsSuccessful => Success?.ToLowerInvariant() == "true";
        //public bool IsPending => Pending?.ToLowerInvariant() == "true";
        //public bool HasError => ErrorOccurred?.ToLowerInvariant() == "true";
        //public decimal? AmountInCents => decimal.TryParse(AmountCents, out var amount) ? amount : null;
        //public long? TransactionIdAsLong => long.TryParse(TransactionId, out var id) ? id : null;
        //public long? OrderIdAsLong => long.TryParse(OrderId, out var orderId) ? orderId : null;
        //public DateTime? CreatedAtDateTime => DateTime.TryParse(CreatedAt, out var createdAt) ? createdAt : null;

        // Validation method for HMAC
        //public bool IsValidHmac(string secretKey)
        //{
        //    if (string.IsNullOrEmpty(Hmac) || string.IsNullOrEmpty(secretKey))
        //        return false;

        //    // Build the string to be hashed (order matters and must match Paymob's specification)
        //    var dataToHash = $"{AmountCents}{CreatedAt}{Currency}{ErrorOccurred}{HasError}" +
        //                   $"{Id}{IntegrationId}{IsAuth}{IsCapture}{IsRefund}{IsStandalonePayment}" +
        //                   $"{IsVoid}{MerchantOrderId}{OrderId}{Owner}{Pending}{SourceDataPan}" +
        //                   $"{SourceDataSubType}{SourceDataType}{Success}";

        //    using var hmac = new System.Security.Cryptography.HMACSHA512(System.Text.Encoding.UTF8.GetBytes(secretKey));
        //    var hash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(dataToHash));
        //    var computedHmac = Convert.ToHexString(hash).ToLowerInvariant();

        //    return computedHmac == Hmac?.ToLowerInvariant();
        //}  
        #endregion
        #endregion 

    }
}
