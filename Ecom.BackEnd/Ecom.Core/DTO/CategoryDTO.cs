using Ecom.Core.Entities.product;

namespace Ecom.Core.DTO
{
    public record CategoryDTO(
        string Name,
        string Description
    );
    

    public record UpdateCategoryDTO(int id, string Name, string Description);


    public static class CategoryExtensions 
    {
        public static Category ToCategory(this UpdateCategoryDTO categoryDTO)
        {
            return new Category
            {
                Id = categoryDTO.id,
                Name = categoryDTO.Name,
                Description = categoryDTO.Description
            };
        }

        public static Category ToCategory(this CategoryDTO categoryDTO)
        {
            return new Category
            {
                Name = categoryDTO.Name,
                Description = categoryDTO.Description
            };
        }

        public static CategoryDTO ToCategoryDTO(this Category category)
        {
            return new CategoryDTO(
                category.Name,
                category.Description
            );
        }
    }
}
