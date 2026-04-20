using EquinoxBE.Dto;
using EquinoxBE.Entities;

namespace EquinoxBE.Mappers
{
    public static class BrandMapper
    {
        public static Brand ToEntity(BrandRequest request)
        {
            return new Brand
            {
                Name = request.Name,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };
        }

        public static BrandResponse ToResponse(Brand brand)
        {
            return new BrandResponse
            {
                Id = brand.Id,
                Name = brand.Name ?? string.Empty,
                CreatedAt = brand.CreatedAt,
                UpdatedAt = brand.UpdatedAt
            };
        }
    }
}
