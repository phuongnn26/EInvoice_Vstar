using System;

namespace SINVOICE.Models
{
    public class OriginalInvoiceModel
    {
        public string NumAtCard { get; set; }
        public string U_InvoiceIssuedDate { get; set; }
        public string U_TransactionUuid { get; set; }
        public string U_TemplateCode { get; set; }
        public string U_InvoiceSeries { get; set; }
        public double DocTotalwoTax { get; set; }
        public DateTime TaxDate { get; set; }
    }
}
