using Ecom.Core.DTO;
using Ecom.Core.Entities;
using Ecom.Core.Entities.product;
using Microsoft.AspNetCore.Http;

namespace Ecom.Core.DTO
{
    public record ProductDTO
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal NewPrice { get; set; }
        public virtual List<PhotoDTO>? Photos { get; set; }
        public string? CategoryName { get; set; }
    }



    public record AddProductDTO
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal NewPrice { get; set; }
        public decimal OldPrice { get; set; }

        public int CategoryId { get; set; }
        public IFormFileCollection? Photos { get; set; }
    }


    public record UpdateProductDTO:AddProductDTO
    {
        public int Id { get; set; }

    }




    public static class ProductExtensions
    {
        public static ProductDTO ToProductDTO(this Product product)
        {
            return new ProductDTO
            {
                Name = product.Name,
                Description = product.Description,
                NewPrice = product.NewPrice,
                Photos = product.Photos?.ConvertAll(photo => new PhotoDTO
                {
                    ImageName = photo.ImageName,
                    ProductId = photo.ProductId
                }),
                CategoryName = product.Category?.Name
            };
        }


        public static Product ToProduct(this ProductDTO productDTO)
        {
            return new Product
            {
                Name = productDTO.Name,
                Description = productDTO.Description,
                NewPrice = productDTO.NewPrice,
                Photos = productDTO.Photos?.ConvertAll(photoDTO => new Photo
                {
                    ImageName = photoDTO.ImageName,
                    ProductId = photoDTO.ProductId
                }),
                Category = new Category { Name = productDTO.CategoryName }
            };
        }
   
    
        public static Product ToProduct(this AddProductDTO addProductDTO)
        {
            return new Product
            {
                Name = addProductDTO.Name,
                Description = addProductDTO.Description,
                NewPrice = addProductDTO.NewPrice,
                OldPrice = addProductDTO.OldPrice,
                CategoryId = addProductDTO.CategoryId
            };
        }
    }



}