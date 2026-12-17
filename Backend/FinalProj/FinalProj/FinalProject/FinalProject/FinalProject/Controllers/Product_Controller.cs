using FinalProject.Core.Models;
using FinalProject.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IO;

namespace FinalProject.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Product_Controller : ControllerBase
    {
        private readonly IProduct_Service productService;

        public Product_Controller(IProduct_Service service)
        {
            productService = service;
        }

        [HttpGet]
        public IActionResult SEARCH_PRODUCTS(
            string? search,
            int? categoryId,
            int? plantTypeId,
            int? lightId,
            decimal? minPrice,
            decimal? maxPrice,
            string? sortBy,
            string? sortDir,
            int page = 1,
            int pageSize = 50)
        {
            var result = productService.SEARCH_PRODUCTS(
                search,
                categoryId,
                plantTypeId,
                lightId,
                minPrice,
                maxPrice,
                sortBy,
                sortDir,
                page,
                pageSize);

            return Ok(result);
        }

        [HttpGet("featured")]
        public IActionResult GET_FEATURED_PRODUCTS()
        {
            return Ok(productService.GET_FEATURED_PRODUCTS());
        }

        [HttpGet("bestsellers")]
        public IActionResult GET_BEST_SELLERS()
        {
            return Ok(productService.GET_BEST_SELLERS());
        }

        [HttpGet("{productId}")]
        public IActionResult GET_PRODUCT_BY_ID(int productId)
        {
            var result = productService.GET_PRODUCT_BY_ID(productId);

            if (result == null)
                return NotFound("Product not found");

            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult CREATE_PRODUCT([FromBody] Product product)
        {
            try
            {
                productService.CREATE_PRODUCT(product);
                return Ok("Product created successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());

                return StatusCode(500, ex.Message);
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPut]
        public IActionResult UPDATE_PRODUCT([FromBody] Product product)
        {
            productService.UPDATE_PRODUCT(product);
            return Ok("Product updated successfully");
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{productId}")]
        public IActionResult DELETE_PRODUCT(int productId)
        {
            try
            {
                productService.DELETE_PRODUCT(productId);
                return Ok("Product deleted successfully");
            }
            catch (InvalidOperationException exception)
            {
                return BadRequest(exception.Message);
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("upload-image")]
        public async Task<IActionResult> UPLOAD_IMAGE(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Please select an image.");

            // Allow only image extensions
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
                return BadRequest("Only JPG, JPEG, PNG and WEBP images are allowed.");

            // Limit image size to 5 MB
            if (file.Length > 5 * 1024 * 1024)
                return BadRequest("Image size must not exceed 5 MB.");

            // Create wwwroot/IMAGES automatically
            var folderPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                "IMAGES"
            );

            Directory.CreateDirectory(folderPath);

            // Generate a unique filename
            var fileName = $"{Guid.NewGuid()}{extension}";

            var filePath = Path.Combine(folderPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // Return the relative path to Angular
            return Ok(new
            {
                imageUrl = $"IMAGES/{fileName}"
            });
        }
    }
}
