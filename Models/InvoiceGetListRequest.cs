using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SINVOICE.Models
{
    public class InvoiceGetListRequest
    {
        [JsonProperty("supplierTaxCode")]
        public string SupplierTaxCode { get; set; }
        [JsonProperty("fromDate")]
        public string FromDate { get; set; }
        [JsonProperty("toDate")]
        public string ToDate { get; set; }
    }
}
