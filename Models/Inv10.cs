namespace SINVOICE.Models
{
    public class Inv10
    {
        public int DocEntry { get; set; }
        public string LineSeq { get; set; }
        public int AftLineNum { get; set; }
        public int OrderNum { get; set; }
        public string LineType { get; set; }
        public string LineText { get; set; }
        public int ObjType { get; set; }
    }
}
