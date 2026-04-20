namespace EquinoxBE.Dto
{
    public class SaleRequest
    {
        public int CustomerId { get; set; }
        public int UserId { get; set; }
        public List<SaleDetailRequest> SaleDetails { get; set; } = new();
    }
}
