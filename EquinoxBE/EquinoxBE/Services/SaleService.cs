using EquinoxBE.Context;
using EquinoxBE.Dto;
using EquinoxBE.Entities;
using EquinoxBE.Interfaces;
using EquinoxBE.Mappers;
using Microsoft.EntityFrameworkCore;

namespace EquinoxBE.Services
{
    public class SaleService : ISaleService
    {
        private readonly EquinoxDbContext _context;

        public SaleService(EquinoxDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<SaleResponse>> GetAllAsync()
        {
            var sales = await _context.Sales
                .Include(s => s.Customer)
                .Include(s => s.User)
                .Include(s => s.SaleDetails)
                    .ThenInclude(d => d.Product)
                        .ThenInclude(p => p.Brand)   
                .Include(s => s.SaleDetails)
                        .ThenInclude(d => d.Product)
                            .ThenInclude(p => p.Categories)
                .ToListAsync();

            return sales.Select(SaleMapper.ToResponse);
        }

        public async Task<SaleResponse?> GetByIdAsync(int id)
        {
            var sale = await _context.Sales
                .Include(s => s.Customer)
                .Include(s => s.User)
                .Include(s => s.SaleDetails).ThenInclude(d => d.Product)
                .FirstOrDefaultAsync(s => s.Id == id);

            return sale == null ? null : SaleMapper.ToResponse(sale);
        }

        public async Task<bool> CreateAsync(SaleRequest request)
        {
            var sale = new Sale
            {
                CustomerId = request.CustomerId,
                UserId = request.UserId,
                SaleDate = DateTime.Now,
                Status = "PENDIENTE"
            };

            foreach (var detail in request.SaleDetails)
            {
                var product = await _context.Products.FindAsync(detail.ProductId);
                if (product == null)
                    throw new Exception($"Producto con ID {detail.ProductId} no encontrado.");

                // Validar stock
                if (product.Stock < detail.Quantity)
                    throw new Exception($"Stock insuficiente para el producto '{product.Name}'. Disponible: {product.Stock}");
                // ⚠️ Nueva validación: stock menor a 5
                if (product.Stock < 5)
                    throw new Exception($"No se puede realizar la venta. El producto '{product.Name}' tiene menos de 5 unidades en stock.");

                // Validar stock suficiente para la venta
                if (product.Stock < detail.Quantity)
                    throw new Exception($"Stock insuficiente para el producto '{product.Name}'. Disponible: {product.Stock}");

                // Reducir stock
                product.Stock -= detail.Quantity;

                var saleDetail = new SaleDetail
                {
                    Product = product,
                    Quantity = detail.Quantity,
                    UnitPrice = product.Price,
                    Subtotal = product.Price * detail.Quantity
                };

                sale.SaleDetails.Add(saleDetail);
            }

            sale.TotalAmount = sale.SaleDetails.Sum(d => d.Subtotal ?? 0);

            _context.Sales.Add(sale);
            await _context.SaveChangesAsync();

            // Opcional: cargar relaciones para respuesta
            await _context.Entry(sale).Reference(s => s.Customer).LoadAsync();
            await _context.Entry(sale).Reference(s => s.User).LoadAsync();
            foreach (var detail in sale.SaleDetails)
            {
                await _context.Entry(detail).Reference(d => d.Product).LoadAsync();
            }

            return true;
        }
    }
}
