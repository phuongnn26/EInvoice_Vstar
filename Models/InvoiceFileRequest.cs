using Newtonsoft.Json;

namespace SINVOICE.Models
{
    public class InvoiceFileRequest
    {
        [JsonProperty("supplierTaxCode")]
        public string SupplierTaxCode { get; set; }
        [JsonProperty("templateCode")]
        public string TemplateCode { get; set; }
        [JsonProperty("invoiceNo")]
        public string InvoiceNo { get; set; }
        [JsonProperty("strIssueDate")]
        public string StrIssueDate { get; set; }
        [JsonProperty("exchangeUser")]
        public string ExchangeUser { get; set; }
    }
}
