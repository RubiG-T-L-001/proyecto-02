using EquinoxBE.Dto;

namespace EquinoxBE.Interfaces
{
    public interface IProductService
    {
        Task<ProductResponse> GetProductAsync(int id);
        Task<IEnumerable<ProductResponse>> GetAllProductsAsync();
        Task<ProductResponse> CreateProductAsync(ProductRequest request);
        Task<ProductResponse> UpdateProductAsync(int id, ProductRequest request);
        Task<bool> DeleteProductAsync(int id);
    }
}
