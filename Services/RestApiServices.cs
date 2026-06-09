using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SINVOICE.Extensions;
using SINVOICE.Factory;
using SINVOICE.Models;
using SINVOICE.Models.ReportModel;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace SINVOICE.Services
{
    public class RestApiServices
    {
        private ISapFactory SapFactory;
        public string AccessToken { get; set; }
        public string PublicKey { get; set; }
        public string SecretKey { get; set; }
        public string RootUrl { get; set; }
        public string AuthUrl { get; private set; }

        public LogFactory LogF = new LogFactory();

        public SInvoiceModel SInvConfig { get; set; }
        private ConfigModel Config { get; set; }

        public RestApiServices()
        {
            //this.RootUrl = ConfigurationManager.AppSettings["RootUrl"].ToString();
            //this.PublicKey = ConfigurationManager.AppSettings["PublicKey"].ToString();
            //this.SecretKey = ConfigurationManager.AppSettings["SecretKey"].ToString();
            SapFactory = My.SapFactory;
            SInvConfig = SapFactory.GetSInvoiceInfo();
            this.RootUrl = SInvConfig.U_Link;
            this.PublicKey = SInvConfig.U_User;
            this.SecretKey = SInvConfig.U_Pass;

            Config = Utils.GetConfig();
        }
        public RestApiServices(string rootUrl, string publicKey, string secretKey)
        {
            this.RootUrl = rootUrl;
            this.PublicKey = publicKey;
            this.SecretKey = secretKey;

            Config = Utils.GetConfig();
        }
        //public RestApiServices(string publicKey, string secretKey)
        //{
        //    this.RootUrl = ConfigurationManager.AppSettings["RootUrl"].ToString();
        //    this.PublicKey = publicKey;
        //    this.SecretKey = secretKey;
        //}
        // Basic auth
        private HttpClient GetHttpClient()
        {
            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri(this.RootUrl);
            client.DefaultRequestHeaders.Accept.Clear();
            client.Timeout = TimeSpan.FromMinutes(30);
            //client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes($"{this.PublicKey}:{this.SecretKey}")));
            return client;
        }
        private HttpClient GetHttpClient(string user, string password)
        {
            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri(this.RootUrl);
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes($"{user}:{password}")));
            return client;
        }
        /// <summary>
        /// Lập hóa đơn nháp
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<InvoiceResponseModel> CreateDraftInvoiceAsync(InvoiceModel model)
        {
            HttpClient client = this.GetHttpClient();
            string requestUri = $"InvoiceWS/createOrUpdateInvoiceDraft/{model.SellerInfo.SellerTaxCode}";
            var content = new StringContent(model.ToJson(), Encoding.UTF8, "application/json");
            var response = await client.PostAsync(requestUri, content);
            var responseString = await response.Content.ReadAsStringAsync();
            var r = JsonConvert.DeserializeObject<InvoiceResponseModel>(responseString);

            return r;
        }

        private async Task<HttpClient> GetHttpClient(string token = "")
        {
            var cookieContainer = new CookieContainer();
            var handler = new HttpClientHandler() { CookieContainer = cookieContainer };
            //handler.ServerCertificateCustomValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true;
            //handler.SslProtocols = SslProtocols.Tls12 | SslProtocols.Tls11 | SslProtocols.Tls;
            if (!string.IsNullOrEmpty(token))
            {
                var jwthandler = new JwtSecurityTokenHandler();
                var jwttoken = jwthandler.ReadToken(token);
                var expDate = jwttoken.ValidTo;
                if (expDate < DateTime.UtcNow.AddMinutes(1))
                    AccessToken = await GetTokenAsync();
            }
            else
            {
                AccessToken = await GetTokenAsync();
            }
            //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AccessToken);
            //client.DefaultRequestHeaders.Add("Cookie", $"\"access_token\":\"{AccessToken}\"");
            cookieContainer.Add(new Uri(this.AuthUrl), new Cookie("access_token", AccessToken));
            var client = new HttpClient(handler);
            client.BaseAddress = new Uri(this.RootUrl);
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            return client;
        }

        private async Task<string> GetTokenAsync()
        {
            HttpClient client = new HttpClient();
            if (string.IsNullOrEmpty(this.AuthUrl))
            {
                Uri uri = new Uri(RootUrl);
                this.AuthUrl = $"{uri.Scheme}://{uri.Host}";
            }
            client.BaseAddress = new Uri(this.AuthUrl);
            client.DefaultRequestHeaders.Accept.Clear();

            string requestUri = "auth/login";
            SInvoiceAuth credentials = new SInvoiceAuth(this.PublicKey, this.SecretKey);
            string jsonString = credentials.ToJson();
            var content = new StringContent(jsonString, Encoding.UTF8, "application/json");
            var response = await client.PostAsync(requestUri, content);
            var responseString = await response.Content.ReadAsStringAsync();
            if (string.IsNullOrEmpty(responseString) || !responseString.Trim().StartsWith("{\"access_token\""))
            {
                throw new InvalidOperationException("Could not get authorization information from " + this.AuthUrl + "\n" + responseString);
            }

            SInvoiceTokenModel tokenModel = JsonConvert.DeserializeObject<SInvoiceTokenModel>(responseString);
            if (string.IsNullOrEmpty(tokenModel.access_token))
            {
                throw new InvalidOperationException("VInvoice Response data: " + responseString);
            }
            return tokenModel.access_token;
        }


        /// <summary>
        /// Get MetaData
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<string> GetMetaDataAsync(string SellerTaxCode, string PatternCode)
        {
            HttpClient client = new HttpClient();
            string requestUri = string.Empty;
            //if (Config.IsVer2 == false)
            //{
            //    client = this.GetHttpClient();
            //    requestUri = $"InvoiceWS/getCustomFields?taxCode={SellerTaxCode}&templateCode={PatternCode}";
            //}
            //else
            //{
            //    client = await this.GetHttpClient(this.AccessToken);
            //    requestUri = $"InvoiceAPI/InvoiceWS/getCustomFields?taxCode={SellerTaxCode}&templateCode={PatternCode}";
            //}

            client = await this.GetHttpClient(this.AccessToken);
            requestUri = $"InvoiceAPI/InvoiceWS/getCustomFields?taxCode={SellerTaxCode}&templateCode={PatternCode}";
            var response = await client.GetAsync(requestUri);
            var responseString = await response.Content.ReadAsStringAsync();
            return responseString;
        }

        /// <summary>
        /// Phát hành/thay thế/điều chỉnh hóa đơn (HSM)
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<InvoiceResponseModel> CreateInvoiceAsync(InvoiceModel model)
        {
            HttpClient client = new HttpClient();
            string requestUri = string.Empty;
            //if (Config.IsVer2 == false)
            //{
            //    client = this.GetHttpClient();
            //    requestUri = $"InvoiceWS/createInvoice/{model.SellerInfo.SellerTaxCode}";
            //}
            //else
            //{
            //    client = await this.GetHttpClient(this.AccessToken);
            //    requestUri = $"InvoiceAPI/InvoiceWS/createInvoice/{model.SellerInfo.SellerTaxCode}";
            //}
            client = await this.GetHttpClient(this.AccessToken);
            requestUri = $"InvoiceAPI/InvoiceWS/createInvoice/{model.SellerInfo.SellerTaxCode}";
            var content = new StringContent(model.ToJson(), Encoding.UTF8, "application/json");
            var response = await client.PostAsync(requestUri, content);

            LogF.Writelog("CreateInvoiceAsync response ", response.ToString());
            var responseString = await response.Content.ReadAsStringAsync();
            var r = JsonConvert.DeserializeObject<InvoiceResponseModel>(responseString);

            return r;
        }

        public async Task<InvoiceFileResponse> CreateInvoiceDraftAsync(InvoiceModel model)
        {
            HttpClient client = new HttpClient();
            string requestUri = string.Empty;
            //if (Config.IsVer2 == false)
            //{
            //    client = this.GetHttpClient();
            //    requestUri = $"InvoiceWS/createInvoiceDraftPreview/{model.SellerInfo.SellerTaxCode}";
            //}
            //else
            //{
            //    client = await this.GetHttpClient(this.AccessToken);
            //    requestUri = $"InvoiceAPI/InvoiceUtilsWS/createInvoiceDraftPreview/{model.SellerInfo.SellerTaxCode}";
            //}
            client = await this.GetHttpClient(this.AccessToken);
            requestUri = $"InvoiceAPI/InvoiceUtilsWS/createInvoiceDraftPreview/{model.SellerInfo.SellerTaxCode}";
            var content = new StringContent(model.ToJson(), Encoding.UTF8, "application/json");
            var response = await client.PostAsync(requestUri, content);
            LogF.Writelog("CreateInvoiceDraftAsync response ", response.ToString());
            var responseString = await response.Content.ReadAsStringAsync();
            var r = JsonConvert.DeserializeObject<InvoiceFileResponse>(responseString);

            return r;
        }
        /// <summary>
        /// Hủy hóa đơn
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<InvoiceResponseModel> CancelInvoiceAsync(CancelInvoiceModel model)
        {
            HttpClient client = new HttpClient();
            string requestUri = string.Empty;
            //if (Config.IsVer2 == false)
            //{
            //    client = this.GetHttpClient();
            //    requestUri = $"InvoiceWS/cancelTransactionInvoice";
            //}
            //else
            //{
            //    client = await this.GetHttpClient(this.AccessToken);
            //    requestUri = $"InvoiceAPI/InvoiceWS/cancelTransactionInvoice";
            //}
            client = await this.GetHttpClient(this.AccessToken);
            requestUri = $"InvoiceAPI/InvoiceWS/cancelTransactionInvoice";
            var content = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("supplierTaxCode", model.SupplierTaxCode),
                new KeyValuePair<string, string>("templateCode", model.TemplateCode),
                new KeyValuePair<string, string>("invoiceNo", model.InvoiceNo),
                new KeyValuePair<string, string>("strIssueDate", model.StrIssueDate),
                new KeyValuePair<string, string>("additionalReferenceDesc", model.AdditionalReferenceDesc),
                new KeyValuePair<string, string>("additionalReferenceDate", model.AdditionalReferenceDate),
            });
            var response = await client.PostAsync(requestUri, content);
            LogF.Writelog("CancelInvoiceAsync response ", response.ToString());
            var responseString = await response.Content.ReadAsStringAsync();
            var r = JsonConvert.DeserializeObject<InvoiceResponseModel>(responseString);

            return r;
        }
        /// <summary>
        /// Lấy file hóa đơn
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<InvoiceFileResponse> GetInvoiceRepresentationFileAsync(InvoiceRepresentationFileRequest model)
        {
            HttpClient client = new HttpClient();
            string requestUri = string.Empty;
            //if (Config.IsVer2 == false)
            //{
            //    client = this.GetHttpClient();
            //    requestUri = $"InvoiceUtilsWS/getInvoiceRepresentationFile";
            //}
            //else
            //{
            //    client = await this.GetHttpClient(this.AccessToken);
            //    requestUri = $"InvoiceAPI/InvoiceUtilsWS/getInvoiceRepresentationFile";
            //}
            client = await this.GetHttpClient(this.AccessToken);
            requestUri = $"InvoiceAPI/InvoiceUtilsWS/getInvoiceRepresentationFile";
            var content = new StringContent(model.ToJson(), Encoding.UTF8, "application/json");
            var response = await client.PostAsync(requestUri, content);
            LogF.Writelog("GetInvoiceRepresentationFileAsync response ", response.ToString());
            var responseString = await response.Content.ReadAsStringAsync();
            var r = JsonConvert.DeserializeObject<InvoiceFileResponse>(responseString);

            return r;
        }
        /// <summary>
        /// Lấy file hóa đơn chuyển đổi (pdf)
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// 
        public async Task<InvoiceDataListResponse> GetInvoiceListAsync(InvoiceGetListRequest model)
        {
            HttpClient client = new HttpClient();
            string requestUri = string.Empty;
            //if (Config.IsVer2 == false)
            //{
            //    client = this.GetHttpClient();
            //    requestUri = $"InvoiceUtilsWS/getListInvoiceDataControl";
            //}
            //else
            //{
            //    client = await this.GetHttpClient(this.AccessToken);
            //    requestUri = $"InvoiceAPI/InvoiceWS/getListInvoiceDataControl";
            //}
            client = await this.GetHttpClient(this.AccessToken);
            requestUri = $"InvoiceAPI/InvoiceUtilsWS/getListInvoiceDataControl";
            var content = new StringContent(model.ToJson(), Encoding.UTF8, "application/json");
            var response = await client.PostAsync(requestUri, content);
            LogF.Writelog("GetInvoiceListAsync response ", response.ToString());
            var responseString = await response.Content.ReadAsStringAsync();
            var r = JsonConvert.DeserializeObject<InvoiceDataListResponse>(responseString);
            return r;
        }
        /// <summary>
        /// Lấy file hóa đơn chuyển đổi (pdf)
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<InvoiceFileResponse> CreateExchangeInvoiceFileAsync(InvoiceFileRequest model)
        {
            HttpClient client = new HttpClient();
            string requestUri = string.Empty;
            //if (Config.IsVer2 == false)
            //{
            //    client = this.GetHttpClient();
            //    requestUri = $"InvoiceWS/createExchangeInvoiceFile";
            //}
            //else
            //{
            //    client = await this.GetHttpClient(this.AccessToken);
            //    requestUri = $"InvoiceAPI/InvoiceWS/createExchangeInvoiceFile";
            //}
            client = await this.GetHttpClient(this.AccessToken);
            requestUri = $"InvoiceAPI/InvoiceWS/createExchangeInvoiceFile";
            var content = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("supplierTaxCode", model.SupplierTaxCode),
                new KeyValuePair<string, string>("templateCode", model.TemplateCode),
                new KeyValuePair<string, string>("invoiceNo", model.InvoiceNo),
                new KeyValuePair<string, string>("strIssueDate", model.StrIssueDate),
                new KeyValuePair<string, string>("exchangeUser", model.ExchangeUser)
            });
            var response = await client.PostAsync(requestUri, content);
            LogF.Writelog("CreateExchangeInvoiceFileAsync response ", response.ToString());
            var responseString = await response.Content.ReadAsStringAsync();
            var r = JsonConvert.DeserializeObject<InvoiceFileResponse>(responseString);

            return r;
        }
        /// <summary>
        /// Tra cứu hóa đơn
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<InvoiceResponseModel> GetInvoicesAsync(InvoicesRequest model)
        {
            HttpClient client = new HttpClient();
            string requestUri = string.Empty;
            //if (Config.IsVer2 == false)
            //{
            //    client = this.GetHttpClient();
            //    requestUri = $"InvoiceUtilsWS/getInvoices";
            //}
            //else
            //{
            //    client = await this.GetHttpClient(this.AccessToken);
            //    requestUri = $"InvoiceAPI/InvoiceWS/getInvoices";
            //}
            client = await this.GetHttpClient(this.AccessToken);
            requestUri = $"InvoiceAPI/InvoiceWS/getInvoices";
            var content = new StringContent(JsonConvert.SerializeObject(model), Encoding.UTF8, "application/json");
            var response = await client.PostAsync(requestUri, content);
            var responseString = await response.Content.ReadAsStringAsync();
            var r = JsonConvert.DeserializeObject<InvoiceResponseModel>(responseString);

            return r;
        }
        /// <summary>
        /// Gửi hóa đơn đến email khách hàng
        /// </summary>
        /// <param name="supplierTaxCode"></param>
        /// <param name="lstTransactionUuid"></param>
        /// <returns></returns>
        public async Task<InvoiceResponseModel> SendInvoiceToCustomerAsync(string supplierTaxCode, string lstTransactionUuid)
        {
            HttpClient client = new HttpClient();
            string requestUri = string.Empty;
            //if (Config.IsVer2 == false)
            //{
            //    client = this.GetHttpClient();
            //    requestUri = $"InvoiceUtilsWS/sendHtmlMailProcess";
            //}
            //else
            //{
            //    client = await this.GetHttpClient(this.AccessToken);
            //    requestUri = $"InvoiceAPI/InvoiceWS/sendHtmlMailProcess";
            //}
            client = await this.GetHttpClient(this.AccessToken);
            requestUri = $"InvoiceAPI/InvoiceWS/sendHtmlMailProcess";
            dynamic model = new JObject();
            model.supplierTaxCode = supplierTaxCode;
            model.lstTransactionUuid = lstTransactionUuid;
            var content = new StringContent(JsonConvert.SerializeObject(model), Encoding.UTF8, "application/json");
            var response = await client.PostAsync(requestUri, content);
            var responseString = await response.Content.ReadAsStringAsync();
            var r = JsonConvert.DeserializeObject<InvoiceResponseModel>(responseString);
            try
            {
                LogF.Writelog("CreateInvoiceAsync ", responseString);
            }
            catch { }
            return r;
        }
    }
}
