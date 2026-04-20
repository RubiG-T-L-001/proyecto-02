namespace EquinoxBE.Dto
{
    public class SaleDetailResponse
    {
        public int Id { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal? Subtotal { get; set; }
        public ProductResponse? Product { get; set; }
    }
}
