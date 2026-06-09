using SINVOICE.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SINVOICE.Factory
{
    public interface ISapFactory
    {
        string GetSapConnect(string ServerIP, string Company, string DBUser, string DBPass);
        string GetUserCode(string UserCode);
        string GetSuperUser(string UserCode);
        string GetWebSite();
        string GetVersion();
        string GetDateTime();
        DateTime GetCurrentDateTime();
        string GetWhsName(string WhsCode);
        string GetAttachPath();
        void SaveAttachment(string ObjType, string DocEntry, string FileName, string FileType, string NumAtCard);
        SInvoiceModel GetSInvoiceInfo();
        IEnumerable<SInvoiceModel> GetLstSInvoiceInfo();
        CompanyInfoModel GetCompanyInfo();
        IEnumerable<string> GetCompanyList();
        string GetServiceLayerUrl();
        string GetDatabaseName();
        IEnumerable<Oinv> GetCreateDocument();
        IEnumerable<Oinv> GetCanceledDocument();
        DocumentModel GetAR(int docEntry);
        DocumentModel GetCR(int docEntry);
        DocumentModel GetAP(int docEntry);
        DocumentModel GetTQ(int docEntry);
        DocumentModel GetTR(int docEntry);
        OriginalInvoiceModel GetOriginalInvoiceInfo(string baseType, int baseEntry);
        string GetInvoiceSyncStatus(int docEntry, string ObjType);
        string GetSO_AR(int docEntry);
        int GetVatPrcnt(string VatGrp);
        int GetCurrencyDecimal(string Currency);
        bool UpdateDocument(int docEntry, string objType, string transactionUuid, string invoiceSeries, string templateCode, string invoiceNo, DateTime IssueDate);
        bool UpdateDocument(int docEntry, string objType);
        IEnumerable<Oinv> GetDocument(string invoiceType, DateTime? fromDate = null, DateTime? toDate = null);
        int GetDocEntry(int DocNum, string ObjType);
        string GetAppVersion();
    }
}
