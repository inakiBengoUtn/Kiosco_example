using kioscoApi.Models;

namespace kioscoApi.DTO
{
    public class CategoryDTO
    {
        public int CategorieId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public static CategoryDTO CategoryToDto(Category c)
        {
            return new CategoryDTO
            {
                CategorieId = c.CategorieId,
                Name = c.Name,
                Description = c.Description
            };
        }
    }
}
