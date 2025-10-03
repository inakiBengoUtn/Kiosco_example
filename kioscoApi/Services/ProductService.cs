using kioscoApi.Data;
using kioscoApi.DTO;
using kioscoApi.Models;
using kioscoApi.Shared;

namespace kioscoApi.Services
{
    public class ProductService : IProductService
    {
        IProductRepository _repo;
        public ProductService(IProductRepository repo)
        {
            _repo = repo;
        }

        // Obtener todos los productos
        public async Task<Result<List<ProductDTO>>> GetAllProducts()
        {
            List<ProductDTO> lstDto = new List<ProductDTO>();
            List<Product> lst = await _repo.GetAllProducts();

            // Si no hay productos
            if (lst == null || lst.Count == 0)
            {
                return Result<List<ProductDTO>>.Fail("No products found", 404);
            }

            // Solo productos activos
            foreach (var item in lst)
            {
                if (item.Activo)
                    lstDto.Add(ProductDTO.ProductToDto(item));
            }

            return Result<List<ProductDTO>>.Success(lstDto, 200);
        }

        // Obtener productos por filtro
        public Result<List<ProductDTO>> GetProductosByFilter(string? name, string? brand, string? category)
        {
            var lstDto = new List<ProductDTO>();
            List<Product> lst = _repo.GetProductsByFilter(name, brand, category);

            // Si no hay productos
            if (lst == null || lst.Count == 0)
            {
                return Result<List<ProductDTO>>.Fail("No products found with the given filters", 404);
            }

            // Solo productos activos
            foreach (var item in lst)
            {
                lstDto.Add(ProductDTO.ProductToDto(item));
            }
            return Result<List<ProductDTO>>.Success(lstDto, 200);
        }

        // Actualizar precios de un producto
        public Result<int> UpdateProductPrice(int id, decimal? price_cost, decimal? price_sale)
        {
            // Validar que el el precio de costo sea menor al de venta
            if (price_cost > price_sale)
                return Result<int>.Fail("price_cost cannot be greater than price_sale", 400);

            // Debe proporcionar al menos uno de los dos precios
            if (price_cost == null && price_sale == null)
                return Result<int>.Fail("At least one of price_cost or price_sale must be provided", 400);

            bool? result = _repo.UpdatePrice(id, price_cost, price_sale);
            // Si no se encontraron productos con los filtros dados
            if (result == null)
                return Result<int>.Fail("No products found with the given filters", 404);

            // Si la actualización falló
            if (result == false)
                return Result<int>.Fail("Failed to update product price", 500);

            return Result<int>.Success(id, 200);
        }

        public Task<Result<int>> CreateProduct(CreateProductDTO cp)
        {
            if (cp.EsGrabable == null)
                cp.EsGrabable = false;
            if (cp.Activo == null)
                cp.Activo = true;

            Product p = new Product();
            p.Sku = cp.Sku;
            p.Name = cp.Name;
            p.EsGrabable = (bool)cp.EsGrabable;
            p.Activo = (bool)cp.Activo;
            p.PriceCost = cp.PriceCost;
            p.PriceSale = cp.PriceSale;
            p.Unit = cp.Unit;
            p.BrandId = cp.Brand.BrandId;
            p.CategorieId = cp.Categorie.CategorieId;

            var result = _repo.CreateProduct(p);
            if (result.Result == null)
                return Task.FromResult(Result<int>.Fail("A product with the same SKU already exists", 409));
            if (result.Result == false)
                return Task.FromResult(Result<int>.Fail("Failed to create product", 500));

            return Task.FromResult(Result<int>.Success(p.ProductId, 201));
        }

        public Result<int> DeleteProduct(int id)
        {
            var result = _repo.DeleteProduct(id);
            if (result == null)
                return Result<int>.Fail("No products found with the given ID", 404);
            if (result == false)
                return Result<int>.Fail("Failed to delete product", 500);
            return Result<int>.Success(id, 200);
        }
    }
}
