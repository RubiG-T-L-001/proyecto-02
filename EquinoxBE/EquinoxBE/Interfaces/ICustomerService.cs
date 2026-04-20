using EquinoxBE.Dto;

namespace EquinoxBE.Interfaces
{
    public interface ICustomerService
    {
        Task<IEnumerable<CustomerResponse>> GetAllCustomersAsync();
        Task<CustomerResponse?> GetCustomerAsync(int id);
        Task<CustomerResponse> CreateCustomerAsync(CustomerRequest request);
        Task<CustomerResponse?> UpdateCustomerAsync(int id, CustomerRequest request);
        Task<bool> DeleteCustomerAsync(int id);
    }
}
