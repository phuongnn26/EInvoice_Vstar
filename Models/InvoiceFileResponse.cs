using Newtonsoft.Json;

namespace SINVOICE.Models
{
    public class InvoiceFileResponse
    {
        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("fileName")]
        public string FileName { get; set; }

        [JsonProperty("fileToBytes")]
        public byte[] FileToBytes { get; set; }
    }
}
