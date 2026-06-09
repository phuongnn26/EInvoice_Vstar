using System;

namespace SINVOICE.Models
{
    public class Oinv
    {
        public int DocEntry { get; set; }
        public int DocNum { get; set; }
        public DateTime DocDate { get; set; }
        public string DocType { get; set; }
        public string CardCode { get; set; }
        public string CardName { get; set; }
        public string DocCur { get; set; }
        public double DocRate { get; set; }
        public double DocTotal { get; set; }
        public double DiscPrcnt { get; set; }
        public double DiscSum { get; set; }
        public double VatSum { get; set; }
        public double SumTotal { get; set; }
        public double TotalwoVat { get; set; }
        public double AmtWord { get; set; }     
        public double VatPercent { get; set; }
        public string UserSign { get; set; }
        public string NumAtCard { get; set; }
        public string ObjType { get; set; }
        public string Comments { get; set; }
        public string USER_CODE { get; set; }
        public string DocCanceled { get; set; }
        public string Filler { get; set; }
        public string ToWhsCode { get; set; }
        public string U_CreatedBy { get; set; }
        public string U_EInvoice { get; set; }
        public string U_TransactionUuid { get; set; }
        public string U_InvoiceNo { get; set; }
        public string U_InvoiceIssuedDate { get; set; }
        public string U_TemplateCode { get; set; }
        public string U_InvoiceSeries { get; set; }
        public string U_TaxType { get; set; }
        public string U_economicContractNo { get; set; }
        public string U_commandDate { get; set; }
        public string U_commandOf { get; set; }
        public string U_contractNo { get; set; }
        public string U_vehicle { get; set; }
        public string U_vehicleNo { get; set; }

        ///////////
        public string U_LicTracNum { get; set; }
        public string U_BillFullName { get; set; }
        public string U_BillName { get; set; }
        public string U_BillEmail { get; set; }
        public string U_BillAddress { get; set; }
        public string U_ContactPhone { get; set; }
        public string U_ContactPerson { get; set; }
        public string U_HinhThucThanhToan { get; set; }

        public DateTime U_InvoiceIssuedDate1 { get; set; }
    }
}
