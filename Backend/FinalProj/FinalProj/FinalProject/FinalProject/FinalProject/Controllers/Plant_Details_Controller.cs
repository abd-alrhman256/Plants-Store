
using FinalProject.Core.Services;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace FinalProject.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Plant_Details_Controller : ControllerBase
    {
        private readonly IPlant_Details_Service plantDetailsService;

        public Plant_Details_Controller(
            IPlant_Details_Service service)
        {
            plantDetailsService = service;
        }

        [HttpGet]
        public IActionResult GET_PLANT_DETAILS()
        {
            var result = plantDetailsService.GET_PLANT_DETAILS();

            return Ok(result);
        }

        [HttpGet]
        [Route("byProductId/{productId}")]
        public IActionResult GET_PLANT_DETAILS_BY_PRODUCT_ID(int productId)
        {
            var result = plantDetailsService.GET_PLANT_DETAILS_BY_PRODUCT_ID(productId);

            return Ok(result);
        }

        [HttpPost]
        public IActionResult ADD_PLANT_DETAILS(int productId, int plantTypeId)
        {
            plantDetailsService.ADD_PLANT_DETAILS(productId, plantTypeId);

            return Ok("Added successfully");
        }

        [HttpPut]
        public IActionResult UPDATE_PLANT_DETAILS([FromBody] JsonElement data)
        {
            int productId = data.GetProperty("productId").GetInt32();

            int plantTypeId = data.GetProperty("plantTypeId").GetInt32();

            plantDetailsService.UPDATE_PLANT_DETAILS(productId, plantTypeId);

            return Ok("Updated successfully");
        }

        [HttpDelete("{productId}")]
        public IActionResult DELETE_PLANT_DETAILS(int productId)
        {
            plantDetailsService.DELETE_PLANT_DETAILS(productId);

            return Ok("Deleted successfully");
        }
    }
}
