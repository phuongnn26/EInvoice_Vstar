using Newtonsoft.Json;

namespace SINVOICE.Models
{
    public class ServiceLayerCredentials
    {
        [JsonIgnore]
        public string BaseUrl { get; set; }

        [JsonProperty("UserName")]
        public string Username { get; set; }

        [JsonProperty("Password")]
        public string Password { get; set; }

        [JsonProperty("CompanyDB")]
        public string CompanyDB { get; set; }

        public ServiceLayerCredentials()
        {
            this.BaseUrl = "https://192.168.5.249/:50000"; // hardcode or get from configuration
            this.Username = "manager"; // hardcode or get from configuration
            this.Password = "1234"; // hardcode or get from configuration
            this.CompanyDB = "SBODEMOAU"; // hardcode or get from configuration
        }

        public ServiceLayerCredentials(string username, string password, string companyDb)
        {
            this.BaseUrl = "https://192.168.5.249/:50000"; // hardcode or get from configuration
            this.Username = username;
            this.Password = password;
            this.CompanyDB = companyDb;
        }

        public ServiceLayerCredentials(string baseUrl, string username, string password, string companyDb)
        {
            this.BaseUrl = baseUrl;
            this.Username = username;
            this.Password = password;
            this.CompanyDB = companyDb;
        }
    }
}