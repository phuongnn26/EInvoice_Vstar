using Newtonsoft.Json;

namespace SINVOICE.Models
{
    public class InvoicesRequest
    {
        [JsonProperty("supplierTaxCode")]
        public string SupplierTaxCode { get; set; }

        [JsonProperty("invoiceNo")]
        public string InvoiceNo { get; set; }

        [JsonProperty("startDate")]
        public string StartDate { get; set; }

        [JsonProperty("endDate")]
        public string EndDate { get; set; }

        [JsonProperty("invoiceType")]
        public string InvoiceType { get; set; }

        [JsonProperty("rowPerPage")]
        public string RowPerPage { get; set; }

        [JsonProperty("pageNum")]
        public string PageNum { get; set; }

        [JsonProperty("contractNo")]
        public string ContractNo { get; set; }

        [JsonProperty("contractId")]
        public string ContractId { get; set; }

        [JsonProperty("customerId")]
        public string CustomerId { get; set; }

        [JsonProperty("buyerTaxCode")]
        public string BuyerTaxCode { get; set; }

        [JsonProperty("buyerIdNo")]
        public string BuyerIdNo { get; set; }

        [JsonProperty("templateCode")]
        public string TemplateCode { get; set; }

        [JsonProperty("invoiceSeri")]
        public string InvoiceSeri { get; set; }
    }
}
