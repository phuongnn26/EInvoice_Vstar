namespace SINVOICE.Models
{
    public class Inv1
    {
        public int DocEntry { get; set; }
        public int LineNum { get; set; }
        public string ItemCode { get; set; }
        public string Dscription { get; set; }
        public string UomCode { get; set; }
        public string unitMsr { get; set; }
        public double Quantity { get; set; }
        public double Price { get; set; }
        public double VatSum { get; set; }
        public double VatPrcnt { get; set; }
        public string VatGroup { get; set; }
        public string Currency { get; set; }
        public double DiscPrcnt { get; set; }
        public double PriceBefDi { get; set; }
        public double INMPrice { get; set; }
        public double PriceAftDis { get; set; }
        public double PriceAfVAT { get; set; }
        public double LineTotal { get; set; }
        public string Remark { get; set; }
        public string WhsCode { get; set; }
        public string BaseType { get; set; }
        public int BaseEntry { get; set; }
        public int BaseLine { get; set; }

    }
}
