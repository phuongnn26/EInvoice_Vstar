using System.Collections.Generic;

namespace SINVOICE.Models
{
    public class DocumentModel
    {
        public Oinv Header { get; set; }
        public IEnumerable<Inv1> Lines { get; set; }
        public IEnumerable<Inv10> Lines10 { get; set; }
    }
}
