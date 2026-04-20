using EquinoxBE.Context;
using EquinoxBE.Dto;
using EquinoxBE.Entities;
using EquinoxBE.Interfaces;
using EquinoxBE.Mappers;
using Microsoft.EntityFrameworkCore;

namespace EquinoxBE.Services
{
    public class ProductService : IProductService
    {
        private readonly EquinoxDbContext _context;

        public ProductService(EquinoxDbContext context)
        {
            _context = context;
        }

        public async Task<ProductResponse> GetProductAsync(int id)
        {
            var product = await _context.Products
                .Include(p => p.Brand)
                .Include(p => p.Categories)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null) return null!;
            return ProductMapper.ToResponse(product);
        }

        public async Task<IEnumerable<ProductResponse>> GetAllProductsAsync()
        {
            var products = await _context.Products
                .Include(p => p.Brand)
                .Include(p => p.Categories)
                .ToListAsync();

            return products.Select(ProductMapper.ToResponse);
        }

        public async Task<ProductResponse> CreateProductAsync(ProductRequest request)
        {
            var brand = await _context.Brands.FindAsync(request.BrandId);
            if (brand == null)
                throw new Exception($"Brand with ID {request.BrandId} does not exist.");

            var categories = await _context.Categories
                .Where(c => request.CategoryIds.Contains(c.Id))
                .ToListAsync();

            if (categories.Count != request.CategoryIds.Count)
                throw new Exception("Some categories do not exist.");

            var product = ProductMapper.ToEntity(request);
            product.Brand = brand;
            product.Categories = categories;

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return ProductMapper.ToResponse(product);
        }

        public async Task<ProductResponse> UpdateProductAsync(int id, ProductRequest request)
        {
            var product = await _context.Products
                .Include(p => p.Categories)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null) return null!;

            var brand = await _context.Brands.FindAsync(request.BrandId);
            if (brand == null)
                throw new Exception($"Brand with ID {request.BrandId} does not exist.");

            var categories = await _context.Categories
                .Where(c => request.CategoryIds.Contains(c.Id))
                .ToListAsync();

            if (categories.Count != request.CategoryIds.Count)
                throw new Exception("Some categories do not exist.");

            product.Name = request.Name;
            product.Description = request.Description;
            product.Stock = request.Stock;
            product.Price = request.Price;
            product.Brand = brand;
            product.UpdatedAt = DateTime.Now;

            product.Categories.Clear();
            foreach (var category in categories)
            {
                product.Categories.Add(category);
            }

            await _context.SaveChangesAsync();
            return ProductMapper.ToResponse(product);
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            var product = await _context.Products
                .Include(p => p.Categories)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null) return false;

            product.Categories.Clear();

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
