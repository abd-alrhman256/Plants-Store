
using FinalProject.Core.Models;
using FinalProject.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlantCareController : ControllerBase
    {
        private readonly IPlant_Care_Service plantCareService;

        public PlantCareController(IPlant_Care_Service service)
        {
            plantCareService = service;
        }

        [HttpGet]
        public IActionResult GET_ALL_CARE_GUIDES()
        {
            var result = plantCareService.GetAllPlantCare();
            return Ok(result);
        }

        [HttpGet("byType/{plantTypeId}")]
        public IActionResult GET_CARE_GUIDE_BY_TYPE(int plantTypeId)
        {
            var result = plantCareService.GetPlantCareByType(plantTypeId);
            return Ok(result);
        }

        [HttpGet("byLight/{lightId}")]
        public IActionResult GET_CARE_GUIDES_BY_LIGHT(int lightId)
        {
            var result = plantCareService.GetPlantCareByLight(lightId);
            return Ok(result);
        }

        [HttpGet("byWatering/{wateringId}")]
        public IActionResult GET_CARE_GUIDES_BY_WATERING(int wateringId)
        {
            var result = plantCareService.GetPlantCareByWatering(wateringId);
            return Ok(result);
        }

        [HttpPost]
        public IActionResult CREATE_CARE_GUIDE([FromBody] PlantCareInfo plantCareInfo)
        {
            plantCareService.CREATE_CARE_GUIDE(plantCareInfo);
            return Ok();
        }

        [HttpPut]
        public IActionResult UPDATE_CARE_GUIDE([FromBody] PlantCareInfo plantCareInfo)
        {
            plantCareService.UPDATE_CARE_GUIDE(plantCareInfo);
            return Ok();
        }

        [HttpDelete]
        public IActionResult DELETE_CARE_GUIDE(int careGuideId)
        {
            plantCareService.DELETE_CARE_GUIDE(careGuideId);
            return Ok();
        }

    }
}
