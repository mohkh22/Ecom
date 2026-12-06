using Ecom.Api.Helper;
using Ecom.Core.DTO;
using Ecom.Core.Entities.product;
using Ecom.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Ecom.Api.Controllers
{
    public class CategoryController : BaseController
    {
        public CategoryController(IUnitOfWork unitOfWork):base(unitOfWork)
        {

        }

        [HttpGet("get-all-category")]
        public async Task<IActionResult> get()
        {
            try
            {
                IReadOnlyList<Category> categories = await _unitOfWork.CategoryRepository.GetAllAsync();
                if(categories  is null)
                {
                    return  BadRequest(ResponseAPI.ErrorResponse("category not found"));
                }
                return Ok(ResponseAPI.SuccessResponse(categories.Select(c => c.ToCategoryDTO())));
            }
            catch (Exception ex)
            {
                return BadRequest(ResponseAPI.ErrorResponse(ex.Message));
            }
        }

        [HttpGet("get-by-id/{id}")]
        public async Task<IActionResult> getById(int id)
        {
            try
            {
                var cateory = await _unitOfWork.CategoryRepository.GetByIdAsync(id);
                if (cateory is null)
                {
                    return BadRequest(ResponseAPI.ErrorResponse("category not found"));
                }
                return Ok(ResponseAPI.SuccessResponse(cateory.ToCategoryDTO()));
            }
            catch(Exception ex)
            {
                return BadRequest(ResponseAPI.ErrorResponse(ex.Message));
            }
        }


        [HttpPost("add-category")]
        public async Task<IActionResult> addCategory(CategoryDTO categorydto)
        {
            try
            {
                var categoryEntity = categorydto.ToCategory(); 
                await _unitOfWork.CategoryRepository.AddAsync(categoryEntity);
                return Ok(ResponseAPI.SuccessResponse(message:"Category added successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(ResponseAPI.ErrorResponse(ex.Message));
            }
        }


        [HttpPut("update-category")]
        public async Task<IActionResult> updateCategory(UpdateCategoryDTO categorydto)
        {
            try
            {
                var categoryEntity = categorydto.ToCategory(); 
                await _unitOfWork.CategoryRepository.UpdateAsync(categoryEntity);
                return Ok(ResponseAPI.SuccessResponse(message:"Category updated successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(ResponseAPI.ErrorResponse(ex.Message));
            }
        }

        [HttpDelete("delete-category/{id}")]
        public async Task<IActionResult> deleteCategory(int id)
        {
            try
            {
                await _unitOfWork.CategoryRepository.DeleteAsync(id);
                return Ok(ResponseAPI.SuccessResponse(message:"Category deleted successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(ResponseAPI.ErrorResponse(ex.Message));
            }
        } 



    }
}
