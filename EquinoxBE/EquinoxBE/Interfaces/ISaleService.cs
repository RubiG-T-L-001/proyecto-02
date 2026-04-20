using EquinoxBE.Dto;
using EquinoxBE.Entities;

namespace EquinoxBE.Interfaces
{
    public interface ISaleService
    {
        Task<IEnumerable<SaleResponse>> GetAllAsync();
        Task<SaleResponse?> GetByIdAsync(int id);
        Task<bool> CreateAsync(SaleRequest request);
    }
}
