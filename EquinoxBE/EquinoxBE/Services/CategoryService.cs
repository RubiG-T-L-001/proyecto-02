using EquinoxBE.Context;
using EquinoxBE.Dto;
using EquinoxBE.Entities;
using EquinoxBE.Interfaces;
using EquinoxBE.Mappers;
using Microsoft.EntityFrameworkCore;

namespace EquinoxBE.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly EquinoxDbContext _context;

        public CategoryService(EquinoxDbContext context)
        {
            _context = context;
        }

        public async Task<CategoryResponse?> GetCategoryAsync(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            return category == null ? null : CategoryMapper.ToResponse(category);
        }

        public async Task<IEnumerable<CategoryResponse>> GetAllCategoriesAsync()
        {
            var categories = await _context.Categories.ToListAsync();
            return categories.Select(CategoryMapper.ToResponse);
        }

        public async Task<CategoryResponse> CreateCategoryAsync(CategoryRequest request)
        {
            var category = CategoryMapper.ToEntity(request);
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            return CategoryMapper.ToResponse(category);
        }

        public async Task<CategoryResponse?> UpdateCategoryAsync(int id, CategoryRequest request)
        {
            var existing = await _context.Categories.FindAsync(id);
            if (existing == null) return null;

            existing.Description = request.Description;
            existing.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();
            return CategoryMapper.ToResponse(existing);
        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) return false;

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
