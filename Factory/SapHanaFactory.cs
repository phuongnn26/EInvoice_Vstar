using Dapper;
using SINVOICE.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Odbc;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace SINVOICE.Factory
{
    public class SapHanaFactory : ISapFactory
    {
        private string DataBase;

        public string GetSapConnect(string ServerIP, string Company, string DBUser, string DBPass)
        {
            string connectionString;
            if (IntPtr.Size == 8)
            {
                // Do 64-bit stuff
                connectionString = "DRIVER={HDBODBC};";
            }
            else
            {
                // Do 32-bit
                connectionString = "DRIVER={HDBODBC32};";
            }
            //connectionString = "DRIVER={HDBODBC};";
            connectionString += "UID=" + DBUser + ";PWD=" + DBPass + ";SERVERNODE=" + ServerIP + ";CS=" + Company + ";";

            //StringBuilder.DataSourceName = ServerIP;
            //StringBuilder.Server = ServerIP;
            DataBase = Company;
            //StringBuilder.UserName = DBUser;
            //StringBuilder.Password = DBPass;

            return connectionString;
        }

        public string GetUserCode(string UserCode)
        {
            string query = "SELECT \"USERID\" FROM OUSR WHERE USER_CODE = '" + UserCode + "'";
            string r = string.Empty;

            using (var conn = new OdbcConnection(My.SapConnectionString))
            {
                r = conn.ExecuteScalar(query).ToString();
            }
            return r;
        }

        public string GetSuperUser(string UserCode)
        {
            string query = "SELECT IFNULL(\"U_InvAdm\", 'N') \"InvAdm\" FROM OUSR WHERE USER_CODE = '" + UserCode + "' ";
            string r = string.Empty;
            using (var conn = new OdbcConnection(My.SapConnectionString))
            {
                r = conn.ExecuteScalar(query).ToString();
            }
            return r;
        }

        public string GetVersion()
        {
            string query = "CALL Z_SINVOICE_VERSION";
            string r = string.Empty;
            using (var conn = new OdbcConnection(My.SapConnectionString))
            {
                r = conn.ExecuteScalar(query).ToString();
            }
            return r;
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
                string sql = "SELECT CURRENT_TIMESTAMP FROM DUMMY; ";

                using (var conn = new OdbcConnection(My.SapConnectionString))
                {
                    DateTime res = Convert.ToDateTime(conn.ExecuteScalar(sql));
                    r = res.AddMinutes(-5);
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
                string sql = $"SELECT TOP 1 \"WhsName\" FROM OWHS WHERE \"WhsCode\" = '{WhsCode}'; ";

                using (var conn = new OdbcConnection(My.SapConnectionString))
                {
                    r = conn.ExecuteScalar(sql).ToString();
                }
            }
            catch { }
            return r;
        }

        public int GetCurrencyDecimal(string Currency)
        {
            int r = 0;
            try
            {
                string sql = $"SELECT \"Decimals\" FROM OCRN WHERE \"CurrCode\" = '{Currency}'; ";

                using (var conn = new OdbcConnection(My.SapConnectionString))
                {
                    r = Convert.ToInt32(conn.ExecuteScalar(sql));
                }
            }
            catch { }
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
            catch { }
            return v;
        }

        public string GetAttachPath()
        {
            string Path = string.Empty;
            string query = "SELECT TOP 1 \"AttachPath\" FROM \"OADP\"";
            using (var conn = new OdbcConnection(My.SapConnectionString))
            {
                Path = conn.ExecuteScalar(query).ToString();
            }
            return Path;
        }

        public void SaveAttachment(string ObjType, string DocEntry, string FileName, string FileType, string NumAtCard)
        {
            FileType = FileType.Replace(".", string.Empty);

            using (var conn = new OdbcConnection(My.SapConnectionString))
            {
                int MaxID = 0;
                string Path = string.Empty;
                string query = string.Empty;

                query = "SELECT TOP 1 \"AttachPath\" FROM \"OADP\"; ";
                Path = conn.ExecuteScalar(query).ToString();
                Path = Path.Substring(0, Path.Length - 1);

                query = "SELECT IFNULL(MAX(\"AbsEntry\"),0) + 1 FROM \"OATC\"; ";
                MaxID = Convert.ToInt32(conn.ExecuteScalar(query));

                query = "INSERT INTO \"OATC\" VALUES(" + MaxID + ") ;";
                conn.Execute(query);

                query = "UPDATE \"ONNM\" SET \"AutoKey\" = " + MaxID + " WHERE \"ObjectCode\" = '221';";
                conn.Execute(query);

                query = "SELECT IFNULL(MAX(\"Line\"),0) + 1 FROM \"ATC1\" WHERE \"AbsEntry\" = " + MaxID + " ;";
                int LineID = Convert.ToInt32(conn.ExecuteScalar(query));

                // this querry for IP// file
                //sql = "INSERT INTO ATC1(AbsEntry,Line,srcPath,trgtPath,FileName,FileExt,Date,UsrID,Copied,Override) VALUES(" + MaxID + "," + LineID + ",'" + Path + "','" + Path + "','" + FileName + "','" + FileType + "', GETDATE() , 1 ,'Y','N') ;";

                query = "INSERT INTO \"ATC1\"(\"AbsEntry\",\"Line\",\"srcPath\",\"trgtPath\",\"FileName\",\"FileExt\",\"Date\",\"UsrID\",\"Copied\",\"Override\") VALUES(" + MaxID + "," + LineID + ",'" + Path + "','" + Path + "','" + NumAtCard + "','" + FileType + "', CURRENT_DATE , 1 ,'Y','N') ;";
                conn.Execute(query);

                if (ObjType == "13")
                    query = "UPDATE \"OINV\" SET \"AtcEntry\" = " + MaxID + " WHERE \"DocEntry\" = " + DocEntry + " ;";
                if (ObjType == "14")
                    query = "UPDATE \"ORIN\" SET \"AtcEntry\" = " + MaxID + " WHERE \"DocEntry\" = " + DocEntry + " ;";

                conn.Execute(query);
            }

        }

        public SInvoiceModel GetSInvoiceInfo()
        {
            SInvoiceModel r = null;
            string query = "SELECT TOP 1 * FROM \"@SINVOICE\"";

            using (var conn = new OdbcConnection(My.SapConnectionString))
            {
                r = conn.QueryFirstOrDefault<SInvoiceModel>(query);
            }
            return r;
        }
        public IEnumerable<SInvoiceModel> GetLstSInvoiceInfo()
        {
            List<SInvoiceModel> r = new List<SInvoiceModel>();
            string sql = "SELECT * FROM \"@SINVOICE\"";

            using (var conn = new OdbcConnection(My.SapConnectionString))
            {
                r = conn.Query<SInvoiceModel>(sql).ToList();
            }
            return r;
        }


        public CompanyInfoModel GetCompanyInfo()
        {
            CompanyInfoModel r = null;
            string query = "SELECT * FROM \"OADM\"";

            using (var conn = new OdbcConnection(My.SapConnectionString))
            {
                r = conn.QueryFirstOrDefault<CompanyInfoModel>(query);
            }

            return r;
        }

        public IEnumerable<string> GetCompanyList()
        {
            IEnumerable<string> r = null;
            string query = "SELECT \"dbName\" FROM \"SBOCOMMON\".\"SRGC\" ";
            using (var conn = new OdbcConnection(My.SapConnectionString))
            {
                try
                {
                    r = conn.Query<string>(query);
                }
                catch { }
            }
            return r;
        }

        public string GetServiceLayerUrl()
        {
            string url = string.Empty;
            string query = "SELECT \"ACCESSURL\" FROM \"SLDDATA\".\"B1SERVICELAYERS\" ";
            using (var conn = new OdbcConnection(My.SapConnectionString))
            {
                try
                {
                    url = conn.ExecuteScalar<string>(query);
                }
                catch { }
            }
            return url;
        }

        public string GetDatabaseName()
        {
            return DataBase;
        }
        public string GetWebSite()
        {
            string r = string.Empty;
            string query = $"SELECT IFNULL(\"IntrntAdrs\",'') FROM ADM1 ";

            using (var conn = new OdbcConnection(My.SapConnectionString))
            {
                r = conn.ExecuteScalar(query).ToString();
            }
            return r;
        }
        /// <summary>
        /// Get A/R Invoice
        /// </summary>
        /// <returns></returns>
        public IEnumerable<Oinv> GetCreateDocument()
        {
            IEnumerable<Oinv> r = null;
            string query = $"CALL Z_GET_DOCUMENTDATA (NULL, NULL, '{Utils.InvoiceType}') ";
            using (var conn = new OdbcConnection(My.SapConnectionString))
            {
                r = conn.Query<Oinv>(query);
            }
            return r;
        }

        public IEnumerable<Oinv> GetCanceledDocument()
        {
            IEnumerable<Oinv> r = null;
            string query = $"CALL Z_GET_DOCUMENTDATA (NULL, NULL, '{Utils.InvoiceType}');";
            using (var conn = new OdbcConnection(My.SapConnectionString))
            {
                r = conn.Query<Oinv>(sql: query);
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
            string query = null;

            if (Utils.InvoiceType == "01" || Utils.InvoiceType == "02" || Utils.InvoiceType == "05" || Utils.InvoiceType == "06" || Utils.InvoiceType == "09" || Utils.InvoiceType == "10")
                query = $"CALL Z_GET_OINVDATA_DOCENTRY ({docEntry})";
            if (Utils.InvoiceType == "03")
                query = $"CALL Z_GET_ORINDATA_DOCENTRY ({docEntry})";
            if (Utils.InvoiceType == "04")
                query = $"CALL Z_GET_ORPCDATA_DOCENTRY ({docEntry})";

            using (var conn = new OdbcConnection(My.SapConnectionString))
            {
                var oinv = conn.QueryFirstOrDefault<Oinv>(query);
                if (oinv != null)
                {
                    if (Utils.InvoiceType == "01" || Utils.InvoiceType == "02" || Utils.InvoiceType == "05" || Utils.InvoiceType == "06" || Utils.InvoiceType == "09" || Utils.InvoiceType == "10")
                        query = $"CALL Z_GET_INVLINE_DOCENTRY ({docEntry})";
                    if (Utils.InvoiceType == "03" || Utils.InvoiceType == "07" || Utils.InvoiceType == "11")
                        query = $"CALL Z_GET_RINLINE_DOCENTRY ({docEntry})";
                    if (Utils.InvoiceType == "04" || Utils.InvoiceType == "08" || Utils.InvoiceType == "12")
                        query = $"CALL Z_GET_RPCLINE_DOCENTRY ({docEntry})";

                    var inv1s = conn.Query<Inv1>(query);

                    if (Utils.InvoiceType == "01" || Utils.InvoiceType == "02" || Utils.InvoiceType == "05" || Utils.InvoiceType == "06" || Utils.InvoiceType == "09" || Utils.InvoiceType == "10")
                        query = $"SELECT * FROM \"INV10\" WHERE \"DocEntry\" = {docEntry}";
                    if (Utils.InvoiceType == "03" || Utils.InvoiceType == "07" || Utils.InvoiceType == "11")
                        query = $"SELECT * FROM \"RIN10\" WHERE \"DocEntry\" = {docEntry}";
                    if (Utils.InvoiceType == "04" || Utils.InvoiceType == "08" || Utils.InvoiceType == "12")
                        query = $"SELECT * FROM \"RPC10\" WHERE \"DocEntry\" = {docEntry}";

                    var inv10s = conn.Query<Inv10>(query);

                    r = new DocumentModel
                    {
                        Header = oinv,
                        Lines = inv1s.OrderBy(x => x.LineNum),
                        Lines10 = inv10s
                    };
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
            string query = $"CALL Z_GET_ORINDATA_DOCENTRY ({docEntry})";
            using (var conn = new OdbcConnection(My.SapConnectionString))
            {
                var oinv = conn.QueryFirstOrDefault<Oinv>(query);
                if (oinv != null)
                {
                    query = $"SELECT * FROM \"RIN1\" WHERE \"DocEntry\" = {docEntry}";
                    var inv1s = conn.Query<Inv1>(query);

                    query = $"SELECT * FROM \"RIN10\" WHERE \"DocEntry\" = {docEntry}";
                    var inv10s = conn.Query<Inv10>(query);

                    r = new DocumentModel
                    {
                        Header = oinv,
                        Lines = inv1s.OrderBy(x => x.LineNum),
                        Lines10 = inv10s
                    };
                }
            }
            return r;
        }

        public OriginalInvoiceModel GetOriginalInvoiceInfo(string baseType, int baseEntry)
        {
            OriginalInvoiceModel r = null;
            string sql = $"SELECT OINV.\"NumAtCard\", OINV.\"U_InvoiceIssuedDate\", OINV.\"U_TransactionUuid\" , \"U_TemplateCode\" , \"U_InvoiceSeries\",(OINV.\"DocTotal\"-OINV.\"VatSum\") \"DocTotalwoTax\" , \"TaxDate\" FROM RIN1 LEFT JOIN OINV ON RIN1.\"BaseType\" = OINV.\"ObjType\" AND RIN1.\"BaseEntry\" = OINV.\"DocEntry\" WHERE RIN1.\"BaseEntry\" = {baseEntry} and RIN1.\"BaseType\" = '{baseType}'";
            using (var conn = new OdbcConnection(My.SapConnectionString))
            {
                r = conn.QueryFirstOrDefault<OriginalInvoiceModel>(sql);
            }
            return r;
        }


        public DocumentModel GetAP(int docEntry)
        {
            DocumentModel r = null;
            string query = $"CALL Z_GET_ORPCDATA_DOCENTRY ({docEntry})";
            using (var conn = new OdbcConnection(My.SapConnectionString))
            {
                var oinv = conn.QueryFirstOrDefault<Oinv>(query);
                if (oinv != null)
                {
                    query = $"SELECT * FROM \"RPC1\" WHERE \"DocEntry\" = {docEntry}";
                    var inv1s = conn.Query<Inv1>(query);

                    query = $"SELECT * FROM \"RPC10\" WHERE \"DocEntry\" = {docEntry}";
                    var inv10s = conn.Query<Inv10>(query);

                    r = new DocumentModel
                    {
                        Header = oinv,
                        Lines = inv1s.OrderBy(x => x.LineNum),
                        Lines10 = inv10s
                    };
                }
            }
            return r;
        }

        public DocumentModel GetTQ(int docEntry)
        {
            DocumentModel r = null;
            string sql = $"CALL Z_GET_OWTQDATA_DOCENTRY ({docEntry})";
            using (var conn = new OdbcConnection(My.SapConnectionString))
            {
                var oinv = conn.QueryFirstOrDefault<Oinv>(sql);
                if (oinv != null)
                {
                    sql = $"SELECT * FROM \"WTQ1\" WHERE \"DocEntry\" = {docEntry}";
                    var inv1s = conn.Query<Inv1>(sql);

                    sql = $"SELECT * FROM \"WTQ10\" WHERE \"DocEntry\" = {docEntry}";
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
            string sql = $"CALL Z_GET_OWTRDATA_DOCENTRY ({docEntry})";
            using (var conn = new OdbcConnection(My.SapConnectionString))
            {
                var oinv = conn.QueryFirstOrDefault<Oinv>(sql);
                if (oinv != null)
                {
                    sql = $"SELECT * FROM \"WTR1\" WHERE \"DocEntry\" = {docEntry}";
                    var inv1s = conn.Query<Inv1>(sql);

                    sql = $"SELECT * FROM \"WTR10\" WHERE \"DocEntry\" = {docEntry}";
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
            string query = $"CALL Z_GET_SO_AR ({docEntry});";
            using (var conn = new OdbcConnection(My.SapConnectionString))
            {
                SO = conn.ExecuteScalar(query).ToString();
            }
            return SO;
        }

        public int GetVatPrcnt(string VatGrp)
        {
            string query = "SELECT TOP 1 CASE WHEN \"Code\" = 'S0' THEN -2 ELSE \"Rate\" END \"RATE\" FROM \"OVTG\" WHERE \"Code\" = '" + VatGrp + "'";
            int r = 0;
            using (var conn = new OdbcConnection(My.SapConnectionString))
            {
                r = Convert.ToInt32(conn.ExecuteScalar(query));
            }
            return r;
        }

        public bool UpdateDocument(int docEntry, string objType, string transactionUuid, string invoiceSeries, string templateCode, string invoiceNo, DateTime IssueDate)
        {
            if (Utils.GetConfig().AllowIssueBackDate)
            {
                DateTime CurrentDate = GetCurrentDateTime();

                if (CurrentDate.ToShortDateString() != IssueDate.ToShortDateString())
                    IssueDate = CurrentDate;
            }

            string tableName = string.Empty;
            switch (objType)
            {
                case "13":
                    tableName = "OINV";
                    break;
                case "14":
                    tableName = "ORIN";
                    break;
                case "19":
                    tableName = "ORPC";
                    break;
                case "67":
                    tableName = "OWTR";
                    break;
                case "1250000001":
                    tableName = "OWTQ";
                    break;
            }
            if (string.IsNullOrEmpty(tableName))
                return false;
            bool r = false;
            string query = $"UPDATE \"{tableName}\" SET \"U_InvoiceSeries\" = '{invoiceSeries}', \"U_TransactionUuid\" = '{transactionUuid}', \"U_EInvoice\" = 'Y', \"NumAtCard\" = '{invoiceNo}', \"U_InvoiceNo\" = '{invoiceNo}', \"U_TemplateCode\" = '{templateCode}', \"U_InvoiceIssuedDate\" = '{IssueDate.ToString("yyyy/MM/dd HH:mm:ss")}' , \"TaxInvNo\" =  '{Utils.UserName}' WHERE \"DocEntry\" = {docEntry}";
            using (var conn = new OdbcConnection(My.SapConnectionString))
            {
                r = conn.Execute(query) > 0;
                query = $"update JDT1  set \"Ref2\" = '{invoiceNo}'  where \"TransType\" = {objType} and \"BaseRef\" = (Select \"DocNum\" from {tableName} where \"DocEntry\"={docEntry} and \"U_EInvoice\"='Y')";
                conn.Execute(query);
            }
            

            return r;
        }

        public bool UpdateDocument(int docEntry, string objType)
        {
            string tableName = string.Empty;
            switch (objType)
            {
                case "13":
                    tableName = "OINV";
                    break;
                case "14":
                    tableName = "ORIN";
                    break;
                case "19":
                    tableName = "ORPC";
                    break;
                case "67":
                    tableName = "OWTR";
                    break;
                case "1250000001":
                    tableName = "OWTQ";
                    break;
            }

            if (string.IsNullOrEmpty(tableName))
                return false;
            bool r = false;
            string query = $"UPDATE \"{tableName}\" SET \"U_EInvoice\" = 'Y', \"U_InvoiceIssuedDate\" = '{DateTime.Today:yyyy-MM-dd}' WHERE \"DocEntry\" = {docEntry}";
            using (var conn = new OdbcConnection(My.SapConnectionString))
            {
                r = conn.Execute(query) > 0;
            }
            return r;
        }

        public IEnumerable<Oinv> GetDocument(string invoiceType, DateTime? fromDate = null, DateTime? toDate = null)
        {
            IEnumerable<Oinv> r = null;
            string fromD = "NULL";
            string toD = "NULL";
            if (fromDate.HasValue)
                fromD = "'" + fromDate.Value.ToString("yyyy-MM-dd") + "'";
            if (toDate.HasValue)
                toD = "'" + toDate.Value.ToString("yyyy-MM-dd") + "'";
            string query = $"CALL Z_GET_DOCUMENTDATA ({fromD}, {toD}, '{invoiceType}')";
            using (var conn = new OdbcConnection(My.SapConnectionString))
            {
                r = conn.Query<Oinv>(sql: query);
            }
            return r;
        }

        public int GetDocEntry(int DocNum, string ObjType)
        {
            int DocEntry;
            string query = string.Empty;
            switch (ObjType)
            {
                case "13":
                    query = $"SELECT \"DocEntry\" FROM OINV WHERE \"DocNum\" = {DocNum}";
                    break;

                case "14":
                    query = $"SELECT \"DocEntry\" FROM ORIN WHERE \"DocNum\" = {DocNum}";
                    break;

                case "19":
                    query = $"SELECT \"DocEntry\" FROM ORPC WHERE \"DocNum\" = {DocNum}";
                    break;
            }

            using (var conn = new OdbcConnection(My.SapConnectionString))
            {
                DocEntry = Convert.ToInt32(conn.ExecuteScalar(query));
            }
            return DocEntry;
        }

        public string GetInvoiceSyncStatus(int docEntry, string ObjType)
        {
            string U_EInvoice = "N";
            string sql = string.Empty;
            if (ObjType == "13")
                sql = $"SELECT IFNULL(\"U_EInvoice\",'N') FROM OINV WHERE \"DocEntry\" = {docEntry}";
            if (ObjType == "14")
                sql = $"SELECT IFNULL(\"U_EInvoice\",'N') FROM ORIN WHERE \"DocEntry\" = {docEntry}";
            if (ObjType == "19")
                sql = $"SELECT IFNULL(\"U_EInvoice\",'N') FROM ORPC WHERE \"DocEntry\" = {docEntry}";
            if (ObjType == "67")
                sql = $"SELECT IFNULL(\"U_EInvoice\",'N') FROM OTWR WHERE \"DocEntry\" = {docEntry}";
            if (ObjType == "1250000001")
                sql = $"SELECT IFNULL(\"U_EInvoice\",'N') FROM OWTQ WHERE \"DocEntry\" = {docEntry}";

            using (var conn = new OdbcConnection(My.SapConnectionString))
            {
                U_EInvoice = conn.ExecuteScalar(sql).ToString();
            }
            return U_EInvoice;
        }
    }
}
