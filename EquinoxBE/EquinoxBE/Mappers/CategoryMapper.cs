using EquinoxBE.Dto;
using EquinoxBE.Entities;

namespace EquinoxBE.Mappers
{
    public static class CategoryMapper
    {
        public static Category ToEntity(CategoryRequest request)
        {
            return new Category
            {
                Description = request.Description,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };
        }

        public static CategoryResponse ToResponse(Category category)
        {
            return new CategoryResponse
            {
                Id = category.Id,
                Description = category.Description ?? string.Empty,
                CreatedAt = category.CreatedAt,
                UpdatedAt = category.UpdatedAt
            };
        }
    }
}
