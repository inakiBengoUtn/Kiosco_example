using kioscoApi.Models;

namespace kioscoApi.DTO
{
    public class BrandDTO
    {
        public int BrandId { get; set; }
        public string Name { get; set; }

        public static BrandDTO BrandToDto(Brand b)
        {
            return new BrandDTO
            {
                BrandId = b.BrandId,
                Name = b.Name
            };
        }   
    }
}
