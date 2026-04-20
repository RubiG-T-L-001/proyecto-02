namespace EquinoxBE.Dto
{
    public class ProductResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int Stock { get; set; }
        public decimal Price { get; set; }
        public int BrandId { get; set; }
        public List<int> CategoryIds { get; set; } = new();
        public BrandResponse? Brand { get; set; }
        public List<CategoryResponse> Categories { get; set; } = new();
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
