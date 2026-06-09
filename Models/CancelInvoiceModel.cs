namespace SINVOICE.Models
{
    public class CancelInvoiceModel
    {
        public string SupplierTaxCode { get; set; }
        public string TemplateCode { get; set; }
        public string InvoiceNo { get; set; }
        public string StrIssueDate { get; set; }
        public string AdditionalReferenceDesc { get; set; }
        public string AdditionalReferenceDate { get; set; }
    }
}
