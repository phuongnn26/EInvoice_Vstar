using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SINVOICE.Models.ReportModel
{
    public partial class InvoiceDataListResponse
    {
        [JsonProperty("lstInvoiceBO")]
        public List<LstInvoiceBo> LstInvoiceBo { get; set; }
    }

    public partial class LstInvoiceBo
    {
        [JsonProperty("adjustmentType")]
        public string AdjustmentType { get; set; }

        [JsonProperty("invoiceData")]
        public string InvoiceData { get; set; }

    }

    public partial class InvoiceData
    {
        [JsonProperty("generalInvoiceInfo")]
        public GeneralInvoiceInfo GeneralInvoiceInfo { get; set; }

        [JsonProperty("buyerInfo")]
        public BuyerInfo BuyerInfo { get; set; }

        [JsonProperty("sellerInfo")]
        public SellerInfo SellerInfo { get; set; }

        [JsonProperty("extAttribute")]
        public List<ExtAttribute> ExtAttribute { get; set; }

        [JsonProperty("payments")]
        public List<Payment> Payments { get; set; }

        [JsonProperty("deliveryInfo")]
        public DeliveryInfo DeliveryInfo { get; set; }

        [JsonProperty("itemInfo")]
        public List<ItemInfo> ItemInfo { get; set; }

        [JsonProperty("discountItemInfo")]
        public List<object> DiscountItemInfo { get; set; }

        [JsonProperty("summarizeInfo")]
        public SummarizeInfo SummarizeInfo { get; set; }

        [JsonProperty("taxBreakdowns")]
        public List<TaxBreakdown> TaxBreakdowns { get; set; }

        [JsonProperty("metadata")]
        public List<Metadatum> Metadata { get; set; }

        [JsonProperty("customFields")]
        public List<object> CustomFields { get; set; }

        [JsonProperty("meterReading")]
        public List<object> MeterReading { get; set; }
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

        [JsonProperty("buyerPhoneNumber")]
        public string BuyerPhoneNumber { get; set; }

        [JsonProperty("buyerEmail")]
        public string BuyerEmail { get; set; }
    }

    public partial class DeliveryInfo
    {
    }

    public partial class ExtAttribute
    {
        [JsonProperty("key")]
        public string Key { get; set; }

        [JsonProperty("value")]
        public string Value { get; set; }
    }

    public partial class GeneralInvoiceInfo
    {
        [JsonProperty("invoiceType")]
        public string InvoiceType { get; set; }

        [JsonProperty("templateCode")]
        public string TemplateCode { get; set; }

        [JsonProperty("invoiceSeries")]
        public string InvoiceSeries { get; set; }

        [JsonProperty("invoiceNumber")]
        public string InvoiceNumber { get; set; }

        [JsonProperty("invoiceNo")]
        public string InvoiceNo { get; set; }

        [JsonProperty("invoiceIssuedDate")]
        public long InvoiceIssuedDate { get; set; }

        [JsonProperty("invoiceSignedDate")]
        public long InvoiceSignedDate { get; set; }

        [JsonProperty("currencyCode")]
        public string CurrencyCode { get; set; }

        [JsonProperty("adjustmentType")]
        public string AdjustmentType { get; set; }

        [JsonProperty("paymentStatus")]
        public bool PaymentStatus { get; set; }

        [JsonProperty("cusGetInvoiceRight")]
        public bool CusGetInvoiceRight { get; set; }

        [JsonProperty("transactionUuid")]
        public string TransactionUuid { get; set; }

        [JsonProperty("userName")]
        public string UserName { get; set; }

        [JsonProperty("invoiceListId")]
        public long InvoiceListId { get; set; }

        [JsonProperty("supplierId")]
        public long SupplierId { get; set; }

        [JsonProperty("usbToken")]
        public bool UsbToken { get; set; }
    }

    public partial class ItemInfo
    {
        [JsonProperty("lineNumber")]
        public long LineNumber { get; set; }

        [JsonProperty("itemCode")]
        public string ItemCode { get; set; }

        [JsonProperty("selection")]
        public long Selection { get; set; }

        [JsonProperty("itemName")]
        public string ItemName { get; set; }

        [JsonProperty("unitName")]
        public string UnitName { get; set; }

        [JsonProperty("unitPrice")]
        public long UnitPrice { get; set; }

        [JsonProperty("quantity")]
        public long Quantity { get; set; }

        [JsonProperty("itemTotalAmountWithoutTax")]
        public long ItemTotalAmountWithoutTax { get; set; }

        [JsonProperty("itemTotalAmountWithTax")]
        public long ItemTotalAmountWithTax { get; set; }

        [JsonProperty("itemTotalAmountAfterDiscount")]
        public long ItemTotalAmountAfterDiscount { get; set; }

        [JsonProperty("taxPercentage")]
        public long TaxPercentage { get; set; }

        [JsonProperty("taxAmount")]
        public long TaxAmount { get; set; }

        [JsonProperty("discount")]
        public long Discount { get; set; }

        [JsonProperty("itemDiscount")]
        public long ItemDiscount { get; set; }
    }

    public partial class Metadatum
    {
        [JsonProperty("keyTag")]
        public string KeyTag { get; set; }

        [JsonProperty("stringValue")]
        public string StringValue { get; set; }

        [JsonProperty("valueType")]
        public string ValueType { get; set; }

        [JsonProperty("keyLabel")]
        public string KeyLabel { get; set; }

        [JsonProperty("isRequired")]
        public bool IsRequired { get; set; }

        [JsonProperty("isSeller")]
        public bool IsSeller { get; set; }
    }

    public partial class Payment
    {
        [JsonProperty("paymentMethodName")]
        public string PaymentMethodName { get; set; }
    }

    public partial class SellerInfo
    {
        [JsonProperty("sellerLegalName")]
        public string SellerLegalName { get; set; }

        [JsonProperty("sellerTaxCode")]
        public string SellerTaxCode { get; set; }

        [JsonProperty("sellerAddressLine")]
        public string SellerAddressLine { get; set; }

        [JsonProperty("sellerPhoneNumber")]
        public string SellerPhoneNumber { get; set; }
    }

    public partial class SummarizeInfo
    {
        [JsonProperty("sumOfTotalLineAmountWithoutTax")]
        public long SumOfTotalLineAmountWithoutTax { get; set; }

        [JsonProperty("totalAmountWithoutTax")]
        public long TotalAmountWithoutTax { get; set; }

        [JsonProperty("totalTaxAmount")]
        public long TotalTaxAmount { get; set; }

        [JsonProperty("totalAmountWithTax")]
        public long TotalAmountWithTax { get; set; }

        [JsonProperty("totalAmountAfterDiscount")]
        public long TotalAmountAfterDiscount { get; set; }

        [JsonProperty("totalAmountWithTaxInWords")]
        public string TotalAmountWithTaxInWords { get; set; }

        [JsonProperty("isTotalAmountPos")]
        public bool IsTotalAmountPos { get; set; }

        [JsonProperty("isTotalTaxAmountPos")]
        public bool IsTotalTaxAmountPos { get; set; }

        [JsonProperty("isTotalAmtWithoutTaxPos")]
        public bool IsTotalAmtWithoutTaxPos { get; set; }

        [JsonProperty("discountAmount")]
        public long DiscountAmount { get; set; }

        [JsonProperty("isDiscountAmtPos")]
        public bool IsDiscountAmtPos { get; set; }
    }

    public partial class TaxBreakdown
    {
        [JsonProperty("taxPercentage")]
        public long TaxPercentage { get; set; }

        [JsonProperty("taxableAmount")]
        public long TaxableAmount { get; set; }

        [JsonProperty("taxAmount")]
        public long TaxAmount { get; set; }
    }
}
