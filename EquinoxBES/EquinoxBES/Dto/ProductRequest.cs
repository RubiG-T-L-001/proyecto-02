using System.ComponentModel.DataAnnotations.Schema;

namespace EquinoxBE.Dto
{
    public class ProductRequest
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int Stock { get; set; }
        public decimal Price { get; set; }
        public int BrandId { get; set; }
        [NotMapped]
        public IFormFile? ProductImage { get; set; }
        public List<int> CategoryIds { get; set; } = new();
    }
}
