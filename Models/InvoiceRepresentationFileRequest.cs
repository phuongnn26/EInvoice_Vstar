using Newtonsoft.Json;

namespace SINVOICE.Models
{
    public class InvoiceRepresentationFileRequest
    {
        [JsonProperty("supplierTaxCode")]
        public string SupplierTaxCode { get; set; }
        [JsonProperty("invoiceNo")]
        public string InvoiceNo { get; set; }
        [JsonProperty("templateCode")]
        public string TemplateCode { get; set; }
        [JsonProperty("transactionUuid")]
        public string TransactionUuid { get; set; }
        [JsonProperty("fileType")]
        public string FileType { get; set; }
        [JsonProperty("paid")]
        public string Paid { get; set; }
    }
}
