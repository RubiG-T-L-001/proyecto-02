using EquinoxBE.Dto;

namespace EquinoxBE.Interfaces
{
    public interface ICategoryService
    {
        Task<CategoryResponse?> GetCategoryAsync(int id);
        Task<IEnumerable<CategoryResponse>> GetAllCategoriesAsync();
        Task<CategoryResponse> CreateCategoryAsync(CategoryRequest request);
        Task<CategoryResponse?> UpdateCategoryAsync(int id, CategoryRequest request);
        Task<bool> DeleteCategoryAsync(int id);
    }
}
