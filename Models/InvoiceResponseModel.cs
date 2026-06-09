using Newtonsoft.Json;

namespace SINVOICE.Models
{
    public partial class InvoiceResponseModel
    {
        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("result")]
        public Result Result { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("data")]
        public string Data { get; set; }

    }

    public partial class Result
    {
        [JsonProperty("supplierTaxCode")]
        public string SupplierTaxCode { get; set; }

        [JsonProperty("invoiceNo")]
        public string InvoiceNo { get; set; }

        [JsonProperty("transactionID")]
        public string TransactionId { get; set; }

        [JsonProperty("reservationCode")]
        public string ReservationCode { get; set; }
    }
}
