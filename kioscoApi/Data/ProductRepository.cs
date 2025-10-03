using kioscoApi.Models;
using Microsoft.EntityFrameworkCore;

namespace kioscoApi.Data
{
    public class ProductRepository : IProductRepository
    {
        KioscoContext _context;
        public ProductRepository(KioscoContext context)
        {
            _context = context;
        }

        public async Task<List<Product>> GetAllProducts()
        {
            return await _context.Products
                .Include(c => c.Categorie)
                .Include(b => b.Brand)
                .ToListAsync();
        }

        public List<Product> GetProductsByFilter(string? name, string? brand, string? category)
        {
            return _context.Products.Where(p =>
                p.Name.Contains(name ?? "") &&
                p.Brand.Name.Contains(brand ?? "") &&
                p.Categorie.Name.Contains(category ?? ""))
                .Include(c => c.Categorie)
                .Include(b => b.Brand)
                .ToList();
        }

        public bool? UpdatePrice(int id, decimal? price_cost, decimal? price_sale)
        {
            bool hasChanges = false;
            Product? p = _context.Products.FirstOrDefault(p => p.ProductId == id);
            if (p == null) return null;

            if (price_cost > 0)
            {
                p.PriceCost = (decimal)price_cost;
                hasChanges = true;
            }


            if (price_sale > 0)
            {
                p.PriceSale = (decimal)price_sale;
                hasChanges = true;
            }
            
            _context.SaveChanges();
            return hasChanges;
        }

        public async Task<bool?> CreateProduct(Product p)
        {
            // Validar que no exista otro producto con el mismo SKU
            var existingProduct = _context.Products.FirstOrDefault(prod => prod.Sku == p.Sku);
            if (existingProduct != null) return null;
            _context.Products.Add(p);
            var result = await _context.SaveChangesAsync();
            return result > 0;
        }

        public bool? DeleteProduct(int id)
        {
            Product? p = _context.Products.FirstOrDefault(p => p.ProductId == id);

            if (p == null)
                return null;

            _context.Products.Remove(p);
            var result = _context.SaveChanges();
            return result > 0;
        }
    }
}
