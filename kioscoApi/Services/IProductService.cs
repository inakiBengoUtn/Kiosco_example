using kioscoApi.DTO;
using kioscoApi.Shared;

namespace kioscoApi.Services
{
    public interface IProductService
    {
        Task<Result<List<ProductDTO>>> GetAllProducts();

        Result<List<ProductDTO>> GetProductosByFilter(string? name, string? brand, string? category);

        Result<int> UpdateProductPrice(int id, decimal? price_cost, decimal? price_sale);

        Task<Result<int>> CreateProduct(CreateProductDTO p);

        Result<int> DeleteProduct(int id);
    }
}
