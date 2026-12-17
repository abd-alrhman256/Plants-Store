using FinalProject.Core.Models;
using FinalProject.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Product_Specs_Controller : ControllerBase
    {
        private readonly IProduct_Specs_Service productSpecsService;

        public Product_Specs_Controller(IProduct_Specs_Service service)
        {
            productSpecsService = service;
        }

        [HttpGet]
        public IActionResult GET_ALL_PRODUCT_SPECS()
        {
            return Ok(productSpecsService.GET_ALL_PRODUCT_SPECS());
        }

        [HttpGet("byProduct/{productId}")]
        public IActionResult GET_SPECS_BY_PRODUCT_ID(int productId)
        {
            return Ok(productSpecsService.GET_SPECS_BY_PRODUCT_ID(productId));
        }

        [HttpGet("{specId}")]
        public IActionResult GET_SPEC_BY_ID(int specId)
        {
            var result = productSpecsService.GET_SPEC_BY_ID(specId);

            if (result == null)
                return NotFound("Product specification not found");

            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult CREATE_PRODUCT_SPEC([FromBody] ProductSpec spec)
        {
            productSpecsService.CREATE_PRODUCT_SPEC(spec);
            return Ok("Product specification created successfully");
        }

        [Authorize(Roles = "Admin")]
        [HttpPut]
        public IActionResult UPDATE_PRODUCT_SPEC([FromBody] ProductSpec spec)
        {
            productSpecsService.UPDATE_PRODUCT_SPEC(spec);
            return Ok("Product specification updated successfully");
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{specId}")]
        public IActionResult DELETE_PRODUCT_SPEC(int specId)
        {
            productSpecsService.DELETE_PRODUCT_SPEC(specId);
            return Ok("Product specification deleted successfully");
        }
    }
}
