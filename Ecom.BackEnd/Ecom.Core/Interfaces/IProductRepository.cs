using Ecom.Core.DTO;
using Ecom.Core.Entities.product;
using Ecom.Core.Sharing;

namespace Ecom.Core.Interfaces
{
    public interface IProductRepository:IGenericRepository<Product>
    {
        Task<bool> AddAsync(AddProductDTO addProductDTO); 
        Task<bool> UpdateAsync(UpdateProductDTO updatedProductDTO);
        Task<IEnumerable<ProductDTO>> GetAllAsync(ProductParams productParams); 
    }
}
