using EquinoxBE.Dto;
using EquinoxBE.Entities;

namespace EquinoxBE.Mappers
{
    public static class ProductMapper
    {
        public static Product ToEntity(ProductRequest request)
        {
            return new Product
            {
                Name = request.Name,
                Description = request.Description,
                Stock = request.Stock,
                Price = request.Price,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };
        }

        public static ProductResponse ToResponse(Product product)
        {
            if (product == null)
            {
                throw new ArgumentNullException(nameof(product), "El producto no puede ser null.");
            }
            return new ProductResponse
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Stock = product.Stock,
                Price = product.Price,
                BrandId = product.Brand.Id,
                CategoryIds = product.Categories.Select(c => c.Id).ToList(),
                Brand = product.Brand != null ? BrandMapper.ToResponse(product.Brand) : null,
                Categories = product.Categories.Select(CategoryMapper.ToResponse).ToList(),
                CreatedAt = product.CreatedAt,
                UpdatedAt = product.UpdatedAt
            };
        }
    }
}
