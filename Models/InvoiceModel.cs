using Newtonsoft.Json;
using System.Collections.Generic;

namespace SINVOICE.Models
{
    public partial class InvoiceModel
    {

        [JsonProperty("generalInvoiceInfo")]
        public GeneralInvoiceInfo GeneralInvoiceInfo { get; set; }

        [JsonProperty("buyerInfo")]
        public BuyerInfo BuyerInfo { get; set; }

        [JsonProperty("sellerInfo")]
        public SellerInfo SellerInfo { get; set; }

        [JsonProperty("payments")]
        public List<Payment> Payments { get; set; }

        [JsonProperty("itemInfo")]
        public List<ItemInfo> ItemInfo { get; set; }

        [JsonProperty("summarizeInfo")]
        public SummarizeInfo SummarizeInfo { get; set; }

        [JsonProperty("taxBreakdowns")]
        public List<TaxBreakdown> TaxBreakdowns { get; set; }

        [JsonProperty("invoiceFile")]
        public InvoiceFile InvoiceFile { get; set; }

        [JsonProperty("metadata")]
        public List<MetaData> MetaData { get; set; }

    }

    public partial class MetaData
    {
        //[JsonProperty("invoiceCustomFieldId")]
        //public string InvoiceCustomFieldId { get; set; }

        //[JsonProperty("invoiceTemplatePrototypeId")]
        //public string InvoiceTemplatePrototypeId { get; set; }

        [JsonProperty("keyLabel")]
        public string KeyLabel { get; set; }

        [JsonProperty("keyTag")]
        public string KeyTag { get; set; }

        [JsonProperty("valueType")]
        public string ValueType { get; set; }

        [JsonProperty("dateValue")]
        public string DateValue { get; set; }

        [JsonProperty("stringValue")]
        public string StringValue { get; set; }

        //[JsonProperty("numberValue")]
        //public string NumberValue { get; set; }

        //[JsonProperty("keyLabel")]
        //public string KeyLabel { get; set; }

        //[JsonProperty("isRequired")]
        //public string IsRequired { get; set; }

        //[JsonProperty("isSeller")]
        //public string IsSeller { get; set; }

    }

    public partial class BuyerInfo
    {
        [JsonProperty("buyerName")]
        public string BuyerName { get; set; }

        [JsonProperty("buyerLegalName")]
        public string BuyerLegalName { get; set; }

        [JsonProperty("buyerTaxCode")]
        public string BuyerTaxCode { get; set; }

        [JsonProperty("buyerAddressLine")]
        public string BuyerAddressLine { get; set; }

        [JsonProperty("buyerPostalCode")]
        public string BuyerPostalCode { get; set; }

        [JsonProperty("buyerDistrictName")]
        public string BuyerDistrictName { get; set; }

        [JsonProperty("buyerCityName")]
        public string BuyerCityName { get; set; }

        [JsonProperty("buyerCountryCode")]
        public string BuyerCountryCode { get; set; }

        [JsonProperty("buyerPhoneNumber")]
        public string BuyerPhoneNumber { get; set; }

        [JsonProperty("buyerFaxNumber")]
        public string BuyerFaxNumber { get; set; }

        [JsonProperty("buyerEmail")]
        public string BuyerEmail { get; set; }

        [JsonProperty("buyerBankName")]
        public string BuyerBankName { get; set; }

        [JsonProperty("buyerBankAccount")]
        public string BuyerBankAccount { get; set; }

        [JsonProperty("buyerIdNo")]
        public string BuyerIdNo { get; set; }

        [JsonProperty("buyerIdType")]

        public string BuyerIdType { get; set; }

        [JsonProperty("buyerCode")]
        public string BuyerCode { get; set; }

        [JsonProperty("buyerBirthDay")]
        public string BuyerBirthDay { get; set; }
    }

    public partial class GeneralInvoiceInfo
    {
        [JsonProperty("invoiceIssuedDate")]
        public string InvoiceIssuedDate { get; set; }

        [JsonProperty("transactionUuid")]
        public string TransactionUuid { get; set; }

        [JsonProperty("invoiceType")]
        public string InvoiceType { get; set; }

        [JsonProperty("templateCode")]
        public string TemplateCode { get; set; }

        [JsonProperty("invoiceSeries")]
        public string InvoiceSeries { get; set; }

        [JsonProperty("currencyCode")]
        public string CurrencyCode { get; set; }

        [JsonProperty("invoiceNote")]
        public string InvoiceNote { get; set; }

        [JsonProperty("adjustmentType")]
        public string AdjustmentType { get; set; }

        [JsonProperty("adjustmentInvoiceType")]
        public string AdjustmentInvoiceType { get; set; }

        [JsonProperty("originalInvoiceId")]
        public string OriginalInvoiceId { get; set; }

        [JsonProperty("originalInvoiceIssueDate")]
        public string OriginalInvoiceIssueDate { get; set; }

        [JsonProperty("additionalReferenceDesc")]
        public string AdditionalReferenceDesc { get; set; }

        [JsonProperty("additionalReferenceDate")]
        public string AdditionalReferenceDate { get; set; }

        [JsonProperty("paymentStatus")]
        public bool PaymentStatus { get; set; }

        [JsonProperty("paymentType")]
        public string PaymentType { get; set; }

        [JsonProperty("paymentTypeName")]
        public string PaymentTypeName { get; set; }

        [JsonProperty("cusGetInvoiceRight")]
        public bool CusGetInvoiceRight { get; set; }

        [JsonProperty("userName")]
        public string UserName { get; set; }
    }

    public partial class InvoiceFile
    {
        [JsonProperty("fileContent")]
        public string FileContent { get; set; }

        [JsonProperty("fileType")]

        public string FileType { get; set; }
    }

    public partial class ItemInfo
    {
        [JsonProperty("lineNumber")]
        public int LineNumber { get; set; }

        [JsonProperty("selection")]
        public int? Selection { get; set; }

        //[JsonProperty("isIncreaseItem")]
        //public bool IsIncreaseItem { get; set; }

        [JsonProperty("itemCode")]
        public string ItemCode { get; set; }

        [JsonProperty("itemName")]
        public string ItemName { get; set; }

        [JsonProperty("unitName")]
        public string UnitName { get; set; }

        [JsonProperty("unitPrice")]
        public double? UnitPrice { get; set; }


        [JsonProperty("quantity")]
        public double? Quantity { get; set; }

        [JsonProperty("itemTotalAmountWithoutTax")]
        public double ItemTotalAmountWithoutTax { get; set; }

        [JsonProperty("itemTotalAmountWithTax")]
        public double ItemTotalAmountWithTax { get; set; }

        [JsonProperty("itemTotalAmountAfterDiscount")]
        public double ItemTotalAmountAfterDiscount { get; set; }

        [JsonProperty("taxPercentage")]
        public int TaxPercentage { get; set; }

        [JsonProperty("taxAmount")]
        public double TaxAmount { get; set; }

        [JsonProperty("adjustmentTaxAmount")]
        public double? AdjustmentTaxAmount { get; set; }

        [JsonProperty("isIncreaseItem")]
        public bool? IsIncreaseItem { get; set; }

        [JsonProperty("discount")]
        public double Discount { get; set; }

        [JsonProperty("itemDiscount")]
        public double ItemDiscount { get; set; }

        [JsonProperty("itemNote")]
        public string ItemNote { get; set; }

        [JsonProperty("batchNo")]
        public string BatchNo { get; set; }

        [JsonProperty("expDate")]
        public string ExpDate { get; set; }
    }

    public partial class Payment
    {
        [JsonProperty("paymentMethodName")]
        public string PaymentMethodName { get; set; }
    }

    public partial class SellerInfo
    {
        [JsonProperty("sellerCode")]
        public string SellerCode { get; set; }

        [JsonProperty("sellerLegalName")]
        public string SellerLegalName { get; set; }
   
        [JsonProperty("sellerTaxCode")]
        public string SellerTaxCode { get; set; }

        [JsonProperty("sellerAddressLine")]
        public string SellerAddressLine { get; set; }

        [JsonProperty("sellerPhoneNumber")]
        public string SellerPhoneNumber { get; set; }

        [JsonProperty("sellerEmail")]
        public string SellerEmail { get; set; }

        [JsonProperty("sellerBankName")]
        public string SellerBankName { get; set; }

        [JsonProperty("sellerBankAccount")]
        public string SellerBankAccount { get; set; }

        [JsonProperty("sellerWebsite")]
        public string SellerWebsite { get; set; }
        [JsonProperty("sellerFaxNumber")]
        public string SellerFaxNumber { get; set; }
        
    }

    public partial class SummarizeInfo
    {
        [JsonProperty("sumOfTotalLineAmountWithoutTax")]
        public double SumOfTotalLineAmountWithoutTax { get; set; }

        [JsonProperty("totalAmountWithoutTax")]
        public double TotalAmountWithoutTax { get; set; }

        [JsonProperty("totalTaxAmount")]
        public double TotalTaxAmount { get; set; }

        [JsonProperty("totalAmountWithTax")]
        public double TotalAmountWithTax { get; set; }

        [JsonProperty("totalAmountAfterDiscount")]
        public double TotalAmountAfterDiscount { get; set; }

        [JsonProperty("totalAmountWithTaxInWords")]
        public string TotalAmountWithTaxInWords { get; set; }

        [JsonProperty("discountAmount")]
        public double DiscountAmount { get; set; }

        [JsonProperty("isTotalAmountPos")]
        public bool? IsTotalAmountPos { get; set; }

        [JsonProperty("isTotalTaxAmountPos")]
        public bool? IsTotalTaxAmountPos { get; set; }

        [JsonProperty("isTotalAmtWithoutTaxPos")]
        public bool? IsTotalAmtWithoutTaxPos { get; set; }

        [JsonProperty("isDiscountAmtPos")]
        public bool? IsDiscountAmtPos { get; set; }
    }

    public partial class TaxBreakdown
    {
        [JsonProperty("taxPercentage")]
        public int TaxPercentage { get; set; }

        [JsonProperty("taxableAmount")]
        public double TaxableAmount { get; set; }

        [JsonProperty("taxAmount")]
        public double TaxAmount { get; set; }
    }
}
