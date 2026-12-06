using Ecom.Api.Helper;
using Ecom.Core.Entities.product;
using Ecom.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Ecom.Api.Controllers
{
    public class ProductController : BaseController
    {
        public ProductController(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        [HttpGet("get-all-product")]
        public async Task<IActionResult> GetAllProducts()
        {
            try
            {
                var products = await _unitOfWork.ProductRepository.GetAllAsync(x => x.Category, x => x.Photos);
                if (products is null)
                {
                    return BadRequest(ResponseAPI.ErrorResponse("No products found"));
                }
                return Ok(ResponseAPI.SuccessResponse(products));
            }
            catch (Exception ex)
            {
                return BadRequest(ResponseAPI.ErrorResponse(ex.Message));
            }
        }
    }
}
