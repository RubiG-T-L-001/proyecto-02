namespace EquinoxBE.Dto
{
    public class SaleResponse
    {
        public int Id { get; set; }
        public DateTime? SaleDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string? Status { get; set; }
        public CustomerResponse? Customer { get; set; }
        public List<SaleDetailResponse> SaleDetails { get; set; } = new();
    }
}
