using SINVOICE.Extensions;
using SINVOICE.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Authentication;
using System.Text;
using System.Threading.Tasks;

namespace LCF_SINVOICE.Services
{
    public class ServiceLayerAPI
    {
        public string BaseUrl { get; set; }
        //public string DbCompany { get; set; }
        private ServiceLayerCredentials _credentials;

        private B1Session _b1Session = new B1Session();

        public ServiceLayerAPI(ServiceLayerCredentials credentials)
        {
            this._credentials = credentials;
        }
        public string DatabaseName { get { return this._credentials.CompanyDB; } }


        public ServiceLayerAPI()
        {

        }

        /// <summary>
        /// Initital httpclient
        /// </summary>
        /// <returns></returns>
        private async Task<HttpClient> GetHttpClientAsync()
        {
            var cookieContainer = new CookieContainer();
            var handler = new HttpClientHandler() { CookieContainer = cookieContainer };
            handler.ServerCertificateCustomValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true;
            handler.SslProtocols = SslProtocols.Tls12 | SslProtocols.Tls11 | SslProtocols.Tls;
            var client = new HttpClient(handler);
            client.BaseAddress = new Uri(_credentials.BaseUrl);
            client.DefaultRequestHeaders.ExpectContinue = false;
            client.Timeout = TimeSpan.FromMinutes(30);
            if (_b1Session.IsExpired())
            {
                await this.GetB1SessionAsync();
            }
            if (!string.IsNullOrEmpty(_b1Session.B1SESSION))
                cookieContainer.Add(client.BaseAddress, new Cookie("B1SESSION", _b1Session.B1SESSION ?? ""));
            if (!string.IsNullOrEmpty(_b1Session.ROUTEID))
                cookieContainer.Add(client.BaseAddress, new Cookie("ROUTEID", _b1Session.ROUTEID ?? ""));
            return client;
        }

        public async Task<B1Session> Login(string dbCompany, string userName, string password)
        {
            var b1Session = new B1Session();
            var cookieContainer = new CookieContainer();
            var handler = new HttpClientHandler() { CookieContainer = cookieContainer };
            handler.ServerCertificateCustomValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true;
            handler.SslProtocols = SslProtocols.Tls12 | SslProtocols.Tls11 | SslProtocols.Tls;
            var client = new HttpClient(handler);
            client.BaseAddress = new Uri(this.BaseUrl);
            client.DefaultRequestHeaders.ExpectContinue = false;
            string requestUri = "/b1s/v1/Login";
            ServiceLayerCredentials credentials = new ServiceLayerCredentials(this.BaseUrl, userName, password, dbCompany);
            this._credentials = credentials;
            string jsonString = credentials.ToJson();
            var content = new StringContent(jsonString, Encoding.UTF8, "application/json");
            var response = await client.PostAsync(requestUri, content).ConfigureAwait(false);
            if (response.StatusCode == HttpStatusCode.OK)
            {
                string jsonResponse = await response.Content.ReadAsStringAsync();
                var loginResponse = jsonResponse.DeserializeObject<LoginResponse>();
                if (loginResponse != null)
                {
                    b1Session.B1ValidTo = DateTime.Now.AddMinutes(loginResponse.SessionTimeout - 1);
                    //_b1Session.B1ValidTo = DateTime.Now.AddMinutes(1);
                }
                IEnumerable<string> cookies = response.Headers.GetValues("Set-Cookie");
                if (cookies.Any())
                {
                    foreach (var item in cookies)
                    {
                        string val;
                        if (item.IndexOf("B1SESSION") >= 0)
                        {
                            val = item.Split(';')[0];
                            b1Session.B1SESSION = val.Replace("B1SESSION=", "");
                        }
                        if (item.IndexOf("ROUTEID") >= 0)
                        {
                            val = item.Split(';')[0];
                            b1Session.ROUTEID = val.Replace("ROUTEID=", "");
                        }
                    }
                }
            }
            else
            {
                string stringErr = await response.Content.ReadAsStringAsync();
                var resErr = stringErr.DeserializeObject<ResponseError>();
                b1Session.ErrMsg = string.Join(" - ", resErr.Error.Code, resErr.Error.Message.Value);
            }
            this._b1Session = b1Session;
            return b1Session;
        }

        public async Task<B1Session> GetB1SessionAsync()
        {
            if (!_b1Session.IsExpired())
                return _b1Session;
            this._b1Session = new B1Session();
            var cookieContainer = new CookieContainer();
            var handler = new HttpClientHandler() { CookieContainer = cookieContainer };
            handler.ServerCertificateCustomValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true;
            handler.SslProtocols = SslProtocols.Tls12 | SslProtocols.Tls11 | SslProtocols.Tls;
            var client = new HttpClient(handler);
            client.BaseAddress = new Uri(_credentials.BaseUrl);
            client.DefaultRequestHeaders.ExpectContinue = false;

            string requestUri = "/b1s/v1/Login";
            string jsonString = _credentials.ToJson();
            var content = new StringContent(jsonString, Encoding.UTF8, "application/json");
            var response = await client.PostAsync(requestUri, content).ConfigureAwait(false);
            if (response.StatusCode == HttpStatusCode.OK)
            {
                string jsonResponse = await response.Content.ReadAsStringAsync();
                var loginResponse = jsonResponse.DeserializeObject<LoginResponse>();
                if (loginResponse != null)
                {
                    _b1Session.B1ValidTo = DateTime.Now.AddMinutes(loginResponse.SessionTimeout - 1);
                    //_b1Session.B1ValidTo = DateTime.Now.AddMinutes(1);
                }
                IEnumerable<string> cookies = response.Headers.GetValues("Set-Cookie");
                if (cookies.Any())
                {
                    string val = string.Empty;
                    foreach (var item in cookies)
                    {
                        if (item.IndexOf("B1SESSION") >= 0)
                        {
                            val = item.Split(';')[0];
                            _b1Session.B1SESSION = val.Replace("B1SESSION=", "");
                        }
                        if (item.IndexOf("ROUTEID") >= 0)
                        {
                            val = item.Split(';')[0];
                            _b1Session.ROUTEID = val.Replace("ROUTEID=", "");
                        }
                    }
                }
            }
            return _b1Session;
        }


        public async Task<HttpResponseMessage> Logout()
        {
            HttpClient client = await GetHttpClientAsync();
            string requestUri = $"/b1s/v1/Logout";
            var response = await client.GetAsync(requestUri);
            if (response.IsSuccessStatusCode)
            {
                _b1Session = new B1Session();
            }
            return response;
        }
    }
}
