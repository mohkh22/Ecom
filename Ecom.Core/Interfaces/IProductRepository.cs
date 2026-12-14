using Ecom.Core.DTO;
using Ecom.Core.Entities.product;

namespace Ecom.Core.Interfaces
{
    public interface IProductRepository:IGenericRepository<Product>
    {
        Task<bool> AddAsync(AddProductDTO addProductDTO); 
        Task<bool> UpdateAsync(UpdateProductDTO updatedProductDTO);
        Task<IEnumerable<Product>> GetAllAsync(string sort, int? categoryId); 
    }
}
