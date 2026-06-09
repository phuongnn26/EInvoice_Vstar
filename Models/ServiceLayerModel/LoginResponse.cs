using Newtonsoft.Json;
using System;

namespace SINVOICE.Models
{
    public partial class LoginResponse : ResponseError
    {
        [JsonIgnore]
        [JsonProperty("odata.metadata")]
        public Uri OdataMetadata { get; set; }

        [JsonProperty("SessionId")]
        public Guid SessionId { get; set; }

        [JsonProperty("Version")]
        public string Version { get; set; }

        [JsonProperty("SessionTimeout")]
        public int SessionTimeout { get; set; }
    }
}