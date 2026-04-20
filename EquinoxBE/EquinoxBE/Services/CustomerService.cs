using EquinoxBE.Dto;
using EquinoxBE.Interfaces;
using EquinoxBE.Mappers;
using EquinoxBE.Context;
using Microsoft.EntityFrameworkCore;

namespace EquinoxBE.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly EquinoxDbContext _context;

        public CustomerService(EquinoxDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CustomerResponse>> GetAllCustomersAsync()
        {
            var customers = await _context.Customers.ToListAsync();
            return customers.Select(CustomerMapper.ToResponse);
        }

        public async Task<CustomerResponse?> GetCustomerAsync(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            return customer == null ? null : CustomerMapper.ToResponse(customer);
        }

        public async Task<CustomerResponse> CreateCustomerAsync(CustomerRequest request)
        {
            var entity = CustomerMapper.ToEntity(request);
            _context.Customers.Add(entity);
            await _context.SaveChangesAsync();
            return CustomerMapper.ToResponse(entity);
        }

        public async Task<CustomerResponse?> UpdateCustomerAsync(int id, CustomerRequest request)
        {
            var existing = await _context.Customers.FindAsync(id);
            if (existing == null) return null;

            existing.FullName = request.FullName;
            existing.Email = request.Email;
            existing.Phone = request.Phone;
            existing.Address = request.Address;
            existing.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return CustomerMapper.ToResponse(existing);
        }

        public async Task<bool> DeleteCustomerAsync(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null) return false;

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
