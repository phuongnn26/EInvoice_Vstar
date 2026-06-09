using Newtonsoft.Json;

namespace SINVOICE.Models
{
    public class SInvoiceModel
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string U_Pattern { get; set; }
        public string U_Serial { get; set; }
        public string U_Link { get; set; }
        public string U_User { get; set; }
        public string U_Pass { get; set; }
    }
    public class SInvoiceAuth
    {
        [JsonProperty("username")]
        public string Username { get; set; }

        [JsonProperty("password")]
        public string Password { get; set; }

        public SInvoiceAuth(string username, string password)
        {
            this.Username = username;
            this.Password = password;
        }
    }

    public class SInvoiceTokenModel
    {
        public string access_token { get; set; }
        public string token_type { get; set; }
        public string refresh_token { get; set; }
        public int expires_in { get; set; }
        public string scope { get; set; }
        public int iat { get; set; }
        public string invoice_cluster { get; set; }
        public int type { get; set; }
        public string jti { get; set; }
    }
}
