
using FinalProject.Core.Services;
using FinalProject.Core.Models;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Plant_Types_Controller : ControllerBase
    {
        private readonly IPlant_Types_Service plantTypesService;

        public Plant_Types_Controller(IPlant_Types_Service service)
        {
            plantTypesService = service;
        }

        // GET ALL PLANT TYPES
        [HttpGet]
        public IActionResult GET_ALL_PLANT_TYPES()
        {
            var result = plantTypesService.GET_ALL_PLANT_TYPES();

            return Ok(result);
        }

        // GET PLANT TYPE BY ID
        [HttpGet("{plantTypeId}")]
        public IActionResult GET_PLANT_TYPE_BY_ID(int plantTypeId)
        {
            var result = plantTypesService.GET_PLANT_TYPE_BY_ID(plantTypeId);

            if (result == null)
                return NotFound("Plant Type not found");

            return Ok(result);
        }

        // CREATE PLANT TYPE
        [HttpPost]
        public IActionResult CREATE_PLANT_TYPE([FromBody] PlantType plantType)
        {
            plantTypesService.CREATE_PLANT_TYPE(plantType);

            return Ok("Plant Type created successfully");
        }

        // UPDATE PLANT TYPE
        [HttpPut]
        public IActionResult UPDATE_PLANT_TYPE([FromBody] PlantType plantType)
        {
            plantTypesService.UPDATE_PLANT_TYPE(plantType);

            return Ok("Plant Type updated successfully");
        }

        // DELETE PLANT TYPE
        [HttpDelete("{plantTypeId}")]
        public IActionResult DELETE_PLANT_TYPE(int plantTypeId)
        {
            try
            {
                plantTypesService.DELETE_PLANT_TYPE(plantTypeId);
                return Ok("Plant Type deleted successfully");
            }
            catch (InvalidOperationException exception)
            {
                return BadRequest(exception.Message);
            }
        }
    }
}
