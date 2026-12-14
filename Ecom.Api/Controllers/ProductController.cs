using Ecom.Api.Helper;
using Ecom.Core.DTO;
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
        public async Task<IActionResult> GetAllProducts(int? categoryId,string sort="" )
        {
            try
            {
                var products = await _unitOfWork.ProductRepository.GetAllAsync(sort, categoryId);
                return Ok(ResponseAPI.SuccessResponse(products));
            }
            catch (Exception ex)
            {
                return BadRequest(ResponseAPI.ErrorResponse(ex.Message));
            }
        }


        [HttpGet("get-by-id/{id}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            try
            {
                var product = await _unitOfWork.ProductRepository.GetByIdAsync(id,x=>x.Category,x=>x.Photos);
                if (product is null)
                {
                    return BadRequest(ResponseAPI.ErrorResponse("Product not found"));
                }
                return Ok(ResponseAPI.SuccessResponse(product.ToProductDTO()));
            }
            catch (Exception ex)
            {
                return BadRequest(ResponseAPI.ErrorResponse(ex.Message));
            }
        }
        [HttpPost("add-product")]
        public async Task<IActionResult> Add(AddProductDTO addProductDTO)
        {
            try
            {
                await _unitOfWork.ProductRepository.AddAsync(addProductDTO);
                return Ok(ResponseAPI.SuccessResponse(message:"Added product Successfully")); 
            }
            catch (Exception ex)
            {

                return BadRequest(ResponseAPI.ErrorResponse(ex.Message)); 
            }
        }

        [HttpPut("update-product")]
        public async Task<IActionResult> update(UpdateProductDTO updatedProductDTO)
        {
            try
            {
                await _unitOfWork.ProductRepository.UpdateAsync(updatedProductDTO);
                return Ok(ResponseAPI.SuccessResponse(message: "Updated product Successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(ResponseAPI.ErrorResponse(ex.Message));
            }
        }


        [HttpDelete("delete-product/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _unitOfWork.ProductRepository.DeleteAsync(id);
                return Ok(ResponseAPI.SuccessResponse(message: "Deleted product Successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(ResponseAPI.ErrorResponse(ex.Message));
            }
        }
    }
}
