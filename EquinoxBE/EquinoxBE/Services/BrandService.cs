using EquinoxBE.Entities;
using EquinoxBE.Context;
using Microsoft.EntityFrameworkCore;
using EquinoxBE.Interfaces;
using EquinoxBE.Dto;
using EquinoxBE.Mappers;

namespace EquinoxBE.Services
{
    public class BrandService : IBrandService
    {
        private readonly EquinoxDbContext _context;

        public BrandService(EquinoxDbContext context)
        {
            _context = context;
        }

        public async Task<BrandResponse> CreateBrandAsync(BrandRequest request)
        {
            var brand = BrandMapper.ToEntity(request);
            _context.Brands.Add(brand);
            await _context.SaveChangesAsync();
            return BrandMapper.ToResponse(brand);
        }

        public async Task<BrandResponse?> GetBrandAsync(int id)
        {
            var brand = await _context.Brands.FindAsync(id);
            return brand != null ? BrandMapper.ToResponse(brand) : null;
        }

        public async Task<IEnumerable<BrandResponse>> GetAllBrandsAsync()
        {
            var brands = await _context.Brands.ToListAsync();
            return brands.Select(BrandMapper.ToResponse);
        }

        public async Task<BrandResponse?> UpdateBrandAsync(int id, BrandRequest request)
        {
            var existing = await _context.Brands.FindAsync(id);
            if (existing == null) return null;

            existing.Name = request.Name;
            existing.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();

            return BrandMapper.ToResponse(existing);
        }

        public async Task<bool> DeleteBrandAsync(int id)
        {
            var brand = await _context.FindAsync<Brand>(id);
            if (brand == null) return false;
            
            _context.Brands.Remove(brand);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
