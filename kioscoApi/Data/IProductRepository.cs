using kioscoApi.Models;

namespace kioscoApi.Data
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAllProducts();

        List<Product> GetProductsByFilter(string? name, string? brand, string? category);

        bool? UpdatePrice(int id, decimal? price_cost, decimal? price_sale);

        Task<bool?> CreateProduct(Product p);

        bool? DeleteProduct(int id);
    }
}
