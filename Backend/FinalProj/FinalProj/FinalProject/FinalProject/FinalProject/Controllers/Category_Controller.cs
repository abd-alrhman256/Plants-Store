using FinalProject.Core.Models;
using FinalProject.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Category_Controller : ControllerBase
    {
        private readonly ICategory_Service categoryService;

        public Category_Controller(ICategory_Service service)
        {
            categoryService = service;
        }

        [HttpGet]
        public IActionResult GET_ALL_CATEGORIES()
        {
            return Ok(categoryService.GET_ALL_CATEGORIES());
        }

        [HttpGet("{categoryId}")]
        public IActionResult GET_CATEGORY_BY_ID(int categoryId)
        {
            var result = categoryService.GET_CATEGORY_BY_ID(categoryId);

            if (result == null)
                return NotFound("Category not found");

            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult CREATE_CATEGORY([FromBody] Category category)
        {
            categoryService.CREATE_CATEGORY(category);
            return Ok("Category created successfully");
        }

        [Authorize(Roles = "Admin")]
        [HttpPut]
        public IActionResult UPDATE_CATEGORY([FromBody] Category category)
        {
            categoryService.UPDATE_CATEGORY(category);
            return Ok("Category updated successfully");
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{categoryId}")]
        public IActionResult DELETE_CATEGORY(int categoryId)
        {
            try
            {
                categoryService.DELETE_CATEGORY(categoryId);
                return Ok("Category deleted successfully");
            }
            catch (InvalidOperationException exception)
            {
                return BadRequest(exception.Message);
            }
        }
    }
}
