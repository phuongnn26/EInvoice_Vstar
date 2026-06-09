using Dapper;
using SINVOICE.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace SINVOICE.Factory
{
    public class SapSqlFactory : ISapFactory
    {

        public string GetSapConnect(string ServerIP, string Company, string DBUser, string DBPass)
        {
            string GetSapConnect = "Data Source=" + ServerIP + ";Initial Catalog=" + Company + ";User Id=" + DBUser + ";Password=" + DBPass + ";MultipleActiveResultSets=true;";

            return GetSapConnect;
        }

        public string GetUserCode(string UserCode)
        {
            string sql = "SELECT USERID FROM OUSR WHERE USER_CODE = '" + UserCode + "'";
            string r = string.Empty;
            using (var conn = new SqlConnection(My.SapConnectionString))
            {
                r = conn.ExecuteScalar(sql).ToString();
            }
            return r;
        }

        public string GetSuperUser(string UserCode)
        {
            string sql = "SELECT ISNULL(U_InvAdm,'N') FROM OUSR WHERE USER_CODE = '" + UserCode + "'";
            string r = string.Empty;
            using (var conn = new SqlConnection(My.SapConnectionString))
            {
                r = conn.ExecuteScalar(sql).ToString();
            }
            return r;
        }
        public string GetWebSite()
        {
            string r = string.Empty;
            string sql = $"SELECT IntrntAdrs FROM ADM1 ";

            using (var conn = new SqlConnection(My.SapConnectionString))
            {
                r = conn.QueryFirstOrDefault(sql);
            }
            return r;
        }
        public string GetVersion()
        {
            string sql = "EXEC Z_SINVOICE_VERSION";
            string r = string.Empty;
            using (var conn = new SqlConnection(My.SapConnectionString))
            {
                r = conn.ExecuteScalar(sql).ToString();
            }
            return r;
        }


        public string GetAppVersion()
        {
            string v = null;
            try
            {
                string updatePath = Path.Combine(Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location), "updater.ini");
                var fileContent = File.ReadLines(updatePath);
                string remoteUri = fileContent.FirstOrDefault(x => x.StartsWith("URL="));
                if (string.IsNullOrEmpty(remoteUri))
                    return v;
                remoteUri = remoteUri.Replace("URL=", string.Empty);
                remoteUri = remoteUri.Replace(" ", string.Empty);
                string fileName = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "AbeoInc", "Temp", "update.txt");
                WebClient myWebClient = new WebClient();
                var content = myWebClient.DownloadString(new Uri(remoteUri));
                string[] stringSeparators = new string[] { "\r\n" };
                fileContent = content.Split(stringSeparators, StringSplitOptions.None);
                v = fileContent.FirstOrDefault(x => x.StartsWith("Version ="));
                v = v.Replace("Version = ", string.Empty);
            }
            catch
            {


            }
            return v;

        }

        public int GetCurrencyDecimal(string Currency)
        {
            int noDecimal;
            string sql = string.Empty;
            sql = $"SELECT Decimals FROM OCRN WHERE CurrCode = '{Currency}'";

            using (var conn = new SqlConnection(My.SapConnectionString))
            {
                noDecimal = Convert.ToInt32(conn.ExecuteScalar(sql));
            }
            return noDecimal;
        }

        public string GetDateTime()
        {
            return GetCurrentDateTime().ToString("yyyyMMddHHmmss");
        }

        public DateTime GetCurrentDateTime()
        {
            DateTime r = DateTime.Now;
            try
            {
                string sql = "SELECT DATEADD(MINUTE,-5,GETDATE())  ";

                using (var conn = new SqlConnection(My.SapConnectionString))
                {
                    r = Convert.ToDateTime(conn.ExecuteScalar(sql));
                }

            }
            catch { }
            return r;
        }

        public string GetWhsName(string WhsCode)
        {
            string r = string.Empty;
            try
            {
                string sql = $"SELECT TOP 1 WhsName FROM OWHS WHERE WhsCode = {WhsCode}; ";

                using (var conn = new SqlConnection(My.SapConnectionString))
                {
                    r = conn.ExecuteScalar(sql).ToString();
                }

            }
            catch { }
            return r;
        }

        public string GetAttachPath()
        {
            string Path = string.Empty;
            string sql = string.Empty;
            using (var conn = new SqlConnection(My.SapConnectionString))
            {
                sql = "SELECT TOP 1 AttachPath FROM OADP";
                Path = conn.ExecuteScalar(sql).ToString();
            }
            return Path;
        }

        public void SaveAttachment(string ObjType, string DocEntry, string FileName, string FileType, string NumAtCard)
        {
            FileType = FileType.Replace(".", string.Empty);

            using (var conn = new SqlConnection(My.SapConnectionString))
            {
                int MaxID = 0;
                string Path = string.Empty;
                string sql = string.Empty;

                sql = "SELECT TOP 1 AttachPath FROM OADP";
                Path = conn.ExecuteScalar(sql).ToString();
                Path = Path.Substring(0, Path.Length - 1);

                sql = "SELECT MAX(AbsEntry) + 1 FROM OATC ;";
                MaxID = Convert.ToInt32(conn.ExecuteScalar(sql));

                sql = "INSERT INTO OATC VALUES(" + MaxID + ") ;";
                conn.Execute(sql);

                sql = "UPDATE ONNM SET AutoKey = " + MaxID + " WHERE ObjectCode = '221';";
                conn.Execute(sql);

                sql = "SELECT ISNULL(MAX(Line),0) + 1 FROM ATC1 WHERE AbsEntry = " + MaxID + " ;";
                int LineID = Convert.ToInt32(conn.ExecuteScalar(sql));

                // this querry for IP// file
                //sql = "INSERT INTO ATC1(AbsEntry,Line,srcPath,trgtPath,FileName,FileExt,Date,UsrID,Copied,Override) VALUES(" + MaxID + "," + LineID + ",'" + Path + "','" + Path + "','" + FileName + "','" + FileType + "', GETDATE() , 1 ,'Y','N') ;";

                sql = "INSERT INTO ATC1(AbsEntry,Line,srcPath,trgtPath,FileName,FileExt,Date,UsrID,Copied,Override) VALUES(" + MaxID + "," + LineID + ",'" + Path + "','" + Path + "','" + NumAtCard + "','" + FileType + "', GETDATE() , 1 ,'Y','N') ;";
                conn.Execute(sql);

                if (ObjType == "13")
                    sql = "UPDATE OINV SET AtcEntry = " + MaxID + " WHERE DocEntry = " + DocEntry + " ;";
                if (ObjType == "14")
                    sql = "UPDATE ORIN SET AtcEntry = " + MaxID + " WHERE DocEntry = " + DocEntry + " ;";

                conn.Execute(sql);
            }

        }

        public SInvoiceModel GetSInvoiceInfo()
        {
            SInvoiceModel r = null;
            string sql = "SELECT TOP 1 * FROM [@SINVOICE]";

            using (var conn = new SqlConnection(My.SapConnectionString))
            {
                r = conn.QueryFirstOrDefault<SInvoiceModel>(sql);
            }
            return r;
        }

        public IEnumerable<SInvoiceModel> GetLstSInvoiceInfo()
        {
            List<SInvoiceModel> r = new List<SInvoiceModel>();
            string sql = "SELECT * FROM [@SINVOICE]";

            using (var conn = new SqlConnection(My.SapConnectionString))
            {
                r = conn.Query<SInvoiceModel>(sql).ToList();
            }
            return r;
        }

        public IEnumerable<string> GetCompanyList()
        {
            IEnumerable<string> r;
            string sql = "SELECT dbName FROM [SBO-COMMON].[dbo].[SRGC] ";
            using (var conn = new SqlConnection(My.SapConnectionString))
            {
                r = conn.Query<string>(sql);
            }
            return r;
        }

        public string GetServiceLayerUrl()
        {
            string url = string.Empty;
            string query = "SELECT ACCESSURL FROM [SLDDATA].[dbo].[B1SERVICELAYERS] ";
            using (var conn = new SqlConnection(My.SapConnectionString))
            {
                try
                {
                    url = conn.ExecuteScalar<string>(query);
                }
                catch { }
            }
            return url;
        }

        public CompanyInfoModel GetCompanyInfo()
        {
            CompanyInfoModel r = null;
            string sql = "SELECT * FROM OADM";

            using (var conn = new SqlConnection(My.SapConnectionString))
            {
                r = conn.QueryFirstOrDefault<CompanyInfoModel>(sql);
            }
            return r;
        }

        public string GetDatabaseName()
        {
            SqlConnectionStringBuilder builder =
                new SqlConnectionStringBuilder(My.SapConnectionString);
            return builder.InitialCatalog;
        }

        /// <summary>
        /// Get A/R Invoice
        /// </summary>
        /// <returns></returns>
        public IEnumerable<Oinv> GetCreateDocument()
        {
            IEnumerable<Oinv> r = null;
            string sql = "Z_GET_DOCUMENTDATA";
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("INVOICETYPE", Utils.InvoiceType);
            using (var conn = new SqlConnection(My.SapConnectionString))
            {
                r = conn.Query<Oinv>(sql: sql, param: parameters, commandType: System.Data.CommandType.StoredProcedure);
            }
            return r;
        }

        public IEnumerable<Oinv> GetCanceledDocument()
        {
            IEnumerable<Oinv> r = null;
            string sql = "Z_GET_DOCUMENTDATA";
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("INVOICETYPE", Utils.InvoiceType);
            using (var conn = new SqlConnection(My.SapConnectionString))
            {
                r = conn.Query<Oinv>(sql: sql, param: parameters, commandType: System.Data.CommandType.StoredProcedure);
            }
            return r;
        }

        /// <summary>
        /// Get A/R
        /// </summary>
        /// <param name="docEntry"></param>
        /// <returns></returns>
        public DocumentModel GetAR(int docEntry)
        {
            DocumentModel r = null;
            string sql = null;

            if (Utils.InvoiceType == "01" || Utils.InvoiceType == "02" || Utils.InvoiceType == "05" || Utils.InvoiceType == "06" || Utils.InvoiceType == "09" || Utils.InvoiceType == "10")
                sql = $"EXEC Z_GET_OINVDATA_DOCENTRY {docEntry}";
            if (Utils.InvoiceType == "03")
                sql = $"EXEC Z_GET_ORINDATA_DOCENTRY {docEntry}";
            if (Utils.InvoiceType == "04")
                sql = $"EXEC Z_GET_ORPCDATA_DOCENTRY {docEntry}";

            using (var conn = new SqlConnection(My.SapConnectionString))
            {
                var oinv = conn.QueryFirstOrDefault<Oinv>(sql);
                if (oinv != null)
                {
                    if (Utils.InvoiceType == "01" || Utils.InvoiceType == "02" || Utils.InvoiceType == "05" || Utils.InvoiceType == "06" || Utils.InvoiceType == "09" || Utils.InvoiceType == "10")
                        sql = $"EXEC Z_GET_INVLINE_DOCENTRY {docEntry}";
                    if (Utils.InvoiceType == "03" || Utils.InvoiceType == "07" || Utils.InvoiceType == "11")
                        sql = $"EXEC Z_GET_RINLINE_DOCENTRY {docEntry}";
                    if (Utils.InvoiceType == "04" || Utils.InvoiceType == "08" || Utils.InvoiceType == "12")
                        sql = $"EXEC Z_GET_RPCLINE_DOCENTRY {docEntry}";

                    var inv1s = conn.Query<Inv1>(sql);

                    if (Utils.InvoiceType == "01" || Utils.InvoiceType == "02" || Utils.InvoiceType == "05" || Utils.InvoiceType == "06" || Utils.InvoiceType == "09" || Utils.InvoiceType == "10")
                        sql = $"SELECT * FROM INV10 WHERE DOCENTRY = {docEntry}";
                    if (Utils.InvoiceType == "03" || Utils.InvoiceType == "07" || Utils.InvoiceType == "11")
                        sql = $"SELECT * FROM RIN10 WHERE DOCENTRY = {docEntry}";
                    if (Utils.InvoiceType == "04" || Utils.InvoiceType == "08" || Utils.InvoiceType == "12")
                        sql = $"SELECT * FROM RPC10 WHERE DOCENTRY = {docEntry}";

                    var inv10s = conn.Query<Inv10>(sql);

                    r = new DocumentModel();
                    r.Header = oinv;
                    r.Lines = inv1s.OrderBy(x => x.LineNum);
                    r.Lines10 = inv10s;
                }
            }
            return r;
        }

        /// <summary>
        /// Get C/R
        /// </summary>
        /// <param name="docEntry"></param>
        /// <returns></returns>
        public DocumentModel GetCR(int docEntry)
        {
            DocumentModel r = null;
            string sql = $"EXEC Z_GET_ORINDATA_DOCENTRY {docEntry}";
            using (var conn = new SqlConnection(My.SapConnectionString))
            {
                var oinv = conn.QueryFirstOrDefault<Oinv>(sql);
                if (oinv != null)
                {
                    sql = $"SELECT * FROM RIN1 WHERE DOCENTRY = {docEntry}";
                    var inv1s = conn.Query<Inv1>(sql);

                    sql = $"SELECT * FROM RIN10 WHERE DOCENTRY = {docEntry}";
                    var inv10s = conn.Query<Inv10>(sql);

                    r = new DocumentModel();
                    r.Header = oinv;
                    r.Lines = inv1s.OrderBy(x => x.LineNum);
                    r.Lines10 = inv10s;
                }
            }
            return r;
        }

        public OriginalInvoiceModel GetOriginalInvoiceInfo(string baseType, int baseEntry)
        {
            OriginalInvoiceModel r = null;
            string sql = $"SELECT OINV.NumAtCard, OINV.U_InvoiceIssuedDate, OINV.U_TransactionUuid , U_TemplateCode , U_InvoiceSeries,(OINV.DocTotal-OINV.VatSum) DocTotalwoTax , TaxDate FROM RIN1 LEFT JOIN OINV ON RIN1.BaseType = OINV.ObjType AND RIN1.BaseEntry = OINV.DocEntry WHERE RIN1.BaseEntry = {baseEntry} and RIN1.BaseType = '{baseType}'";
            using (var conn = new SqlConnection(My.SapConnectionString))
            {
                r = conn.QueryFirstOrDefault<OriginalInvoiceModel>(sql);
            }
            return r;
        }

        public DocumentModel GetAP(int docEntry)
        {
            DocumentModel r = null;
            string sql = $"EXEC Z_GET_ORPCDATA_DOCENTRY {docEntry}";
            using (var conn = new SqlConnection(My.SapConnectionString))
            {
                var oinv = conn.QueryFirstOrDefault<Oinv>(sql);
                if (oinv != null)
                {
                    sql = $"SELECT * FROM RPC1 WHERE DOCENTRY = {docEntry}";
                    var inv1s = conn.Query<Inv1>(sql);

                    sql = $"SELECT * FROM RPC10 WHERE DOCENTRY = {docEntry}";
                    var inv10s = conn.Query<Inv10>(sql);

                    r = new DocumentModel();
                    r.Header = oinv;
                    r.Lines = inv1s.OrderBy(x => x.LineNum);
                    r.Lines10 = inv10s;
                }
            }
            return r;
        }

        public DocumentModel GetTQ(int docEntry)
        {
            DocumentModel r = null;
            string sql = $"EXEC Z_GET_OWTQDATA_DOCENTRY {docEntry}";
            using (var conn = new SqlConnection(My.SapConnectionString))
            {
                var oinv = conn.QueryFirstOrDefault<Oinv>(sql);
                if (oinv != null)
                {
                    sql = $"SELECT * FROM WTQ1 WHERE DOCENTRY = {docEntry}";
                    var inv1s = conn.Query<Inv1>(sql);

                    sql = $"SELECT * FROM WTQ10 WHERE DOCENTRY = {docEntry}";
                    var inv10s = conn.Query<Inv10>(sql);

                    r = new DocumentModel();
                    r.Header = oinv;
                    r.Lines = inv1s.OrderBy(x => x.LineNum);
                    r.Lines10 = inv10s;
                }
            }
            return r;
        }

        public DocumentModel GetTR(int docEntry)
        {
            DocumentModel r = null;
            string sql = $"EXEC Z_GET_OWTRDATA_DOCENTRY {docEntry}";
            using (var conn = new SqlConnection(My.SapConnectionString))
            {
                var oinv = conn.QueryFirstOrDefault<Oinv>(sql);
                if (oinv != null)
                {
                    sql = $"SELECT * FROM WTR1 WHERE DOCENTRY = {docEntry}";
                    var inv1s = conn.Query<Inv1>(sql);

                    sql = $"SELECT * FROM WTR10 WHERE DOCENTRY = {docEntry}";
                    var inv10s = conn.Query<Inv10>(sql);

                    r = new DocumentModel();
                    r.Header = oinv;
                    r.Lines = inv1s.OrderBy(x => x.LineNum);
                    r.Lines10 = inv10s;
                }
            }
            return r;
        }

        public string GetSO_AR(int docEntry)
        {
            string SO = string.Empty;
            string sql = $"EXEC Z_GET_SO_AR {docEntry}";
            using (var conn = new SqlConnection(My.SapConnectionString))
            {
                SO = conn.ExecuteScalar(sql).ToString();
            }
            return SO;
        }

        public int GetVatPrcnt(string VatGrp)
        {
            string sql = "SELECT TOP 1 CASE WHEN Code = 'S4' THEN -2 ELSE Rate END RATE FROM OVTG WHERE Code =  '" + VatGrp + "'";
            int r = 0;
            using (var conn = new SqlConnection(My.SapConnectionString))
            {
                r = Convert.ToInt32(conn.ExecuteScalar(sql));
            }
            return r;
        }

        public bool UpdateDocument(int docEntry, string objType, string transactionUuid, string invoiceSeries, string templateCode, string invoiceNo, DateTime IssueDate)
        {
            if (!Utils.GetConfig().AllowIssueBackDate)
            {
                DateTime CurrentDate = GetCurrentDateTime();

                if (CurrentDate.ToShortDateString() != IssueDate.ToShortDateString())
                    IssueDate = CurrentDate;
            }

            string tableName = string.Empty;
            if (objType == "13")
                tableName = "OINV";
            if (objType == "14")
                tableName = "ORIN";
            if (objType == "19")
                tableName = "ORPC";
            if (objType == "67")
                tableName = "OWTR";
            if (objType == "1250000001")
                tableName = "OWTQ";
            if (string.IsNullOrEmpty(tableName))
                return false;
            bool r = false;
            string sql = $@"UPDATE {tableName} SET U_InvoiceSeries = '{invoiceSeries}', U_TransactionUuid = '{transactionUuid}', U_EInvoice = 'Y', NumAtCard = '{invoiceNo}', U_TemplateCode = '{templateCode}', U_InvoiceIssuedDate = '{IssueDate:yyyyMMdd}' , TaxInvNo =  '{Utils.UserName}'  WHERE DocEntry = {docEntry}";
            using (var conn = new SqlConnection(My.SapConnectionString))
            {
                r = conn.Execute(sql) > 0;
            }
            return r;
        }

        public bool UpdateDocument(int docEntry, string objType)
        {
            string tableName = string.Empty;
            if (objType == "13")
                tableName = "OINV";
            else if (objType == "14")
                tableName = "ORIN";
            else if (objType == "19")
                tableName = "ORPC";
            if (objType == "67")
                tableName = "OWTR";
            if (objType == "1250000001")
                tableName = "OWTQ";
            if (string.IsNullOrEmpty(tableName))
                return false;
            bool r = false;
            string sql = $@"UPDATE {tableName} SET  U_EInvoice = 'Y' , U_InvoiceIssuedDate = '{DateTime.Today:yyyy-MM-dd}' WHERE DocEntry = {docEntry}";
            using (var conn = new SqlConnection(My.SapConnectionString))
            {
                r = conn.Execute(sql) > 0;
            }
            return r;
        }

        public IEnumerable<Oinv> GetDocument(string invoiceType, DateTime? fromDate = null, DateTime? toDate = null)
        {
            IEnumerable<Oinv> r = null;
            string sql = "Z_GET_DOCUMENTDATA";
            DynamicParameters parameters = new DynamicParameters();
            if (fromDate.HasValue)
                parameters.Add("FROMDATE", fromDate);
            if (toDate.HasValue)
                parameters.Add("TODATE", toDate);
            parameters.Add("INVOICETYPE", invoiceType);
            using (var conn = new SqlConnection(My.SapConnectionString))
            {
                r = conn.Query<Oinv>(sql: sql, param: parameters, commandType: System.Data.CommandType.StoredProcedure);
            }
            return r;
        }

        public int GetDocEntry(int DocNum, string ObjType)
        {
            int DocEntry;
            string sql = string.Empty;
            if (ObjType == "13")
                sql = $"SELECT DocEntry FROM OINV WHERE DocNum = {DocNum}";
            if (ObjType == "14")
                sql = $"SELECT DocEntry FROM ORIN WHERE DocNum = {DocNum}";
            if (ObjType == "19")
                sql = $"SELECT DocEntry FROM ORPC WHERE DocNum = {DocNum}";

            using (var conn = new SqlConnection(My.SapConnectionString))
            {
                DocEntry = Convert.ToInt32(conn.ExecuteScalar(sql));
            }
            return DocEntry;
        }

        public string GetInvoiceSyncStatus(int docEntry, string ObjType)
        {
            string U_EInvoice = "N";
            string sql = string.Empty;
            if (ObjType == "13")
                sql = $"SELECT ISNULL(U_EInvoice,'N') FROM OINV WHERE DocEntry = {docEntry}";
            if (ObjType == "14")
                sql = $"SELECT ISNULL(U_EInvoice,'N') FROM ORIN WHERE DocEntry = {docEntry}";
            if (ObjType == "19")
                sql = $"SELECT ISNULL(U_EInvoice,'N') FROM ORPC WHERE DocEntry = {docEntry}";
            if (ObjType == "67")
                sql = $"SELECT ISNULL(U_EInvoice,'N') FROM OTWR WHERE DocEntry = {docEntry}";
            if (ObjType == "1250000001")
                sql = $"SELECT ISNULL(U_EInvoice,'N') FROM OWTQ WHERE DocEntry = {docEntry}";

            using (var conn = new SqlConnection(My.SapConnectionString))
            {
                U_EInvoice = conn.ExecuteScalar(sql).ToString();
            }
            return U_EInvoice;
        }

    }
}
