namespace kioscoApi.DTO
{
    public class CreateProductDTO
    {
        public string Name { get; set; }
        public string Sku { get; set; }
        public decimal PriceCost { get; set; }
        public decimal PriceSale { get; set; }
        public string Unit { get; set; }
        public bool? EsGrabable { get; set; }
        public bool? Activo { get; set; }
        public CategoryDTO Categorie { get; set; }
        public BrandDTO Brand { get; set; }
    }
}
