using EquinoxBE.Dto;
using EquinoxBE.Entities;

namespace EquinoxBE.Interfaces
{
    public interface IBrandService
    {
        Task<BrandResponse> GetBrandAsync(int id);
        Task<IEnumerable<BrandResponse>> GetAllBrandsAsync();
        Task<BrandResponse> CreateBrandAsync(BrandRequest brand);
        Task<BrandResponse> UpdateBrandAsync(int id, BrandRequest brand);
        Task<bool> DeleteBrandAsync(int id);
    }
}
