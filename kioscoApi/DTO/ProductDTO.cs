using kioscoApi.Models;

namespace kioscoApi.DTO
{
    public class ProductDTO
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public string Sku { get; set; }
        public decimal PriceCost { get; set; }
        public decimal PriceSale { get; set; }
        public string Unit { get; set; }
        public bool EsGrabable { get; set; }
        public CategoryDTO Categorie { get; set; }
        public BrandDTO Brand { get; set; }

        public static ProductDTO ProductToDto(Product p)
        {
            return new ProductDTO
            {
                ProductId = p.ProductId,
                Name = p.Name,
                Sku = p.Sku,
                PriceCost = p.PriceCost,
                PriceSale = p.PriceSale,
                Unit = p.Unit,
                EsGrabable = p.EsGrabable,
                Categorie = CategoryDTO.CategoryToDto(p.Categorie),
                Brand = BrandDTO.BrandToDto(p.Brand)
            };
        }
    }
}
