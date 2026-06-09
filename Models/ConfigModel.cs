namespace SINVOICE.Models
{
    public class ConfigModel
    {
        public bool IsSyncCreateARInvoice { get; set; }
        public bool IsSyncCreateARCreditMemo { get; set; }
        public bool IsSyncCancelARInvoice { get; set; }
        public bool IsSyncCancelARCreditMemo { get; set; }
        public bool AllowIssueBackDate { get; set; }
        public bool IsSplitDiscount { get; set; }
        public bool IsDarkMode { get; set; }
        public bool IsAutoDownloadPDF { get; set; }
        public string SkinName { get; set; }
        public int TimeSync { get; set; }
    }
}
