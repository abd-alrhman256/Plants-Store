using FinalProject.Core.Models;
using FinalProject.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Watering_Frequencies_Controller : ControllerBase
    {
        private readonly IWatering_Frequencies_Service wateringService;

        public Watering_Frequencies_Controller(IWatering_Frequencies_Service service)
        {
            wateringService = service;
        }

        [HttpGet]
        public IActionResult GET_ALL_WATERINGS()
        {
            return Ok(wateringService.GET_ALL_WATERINGS());
        }

        [HttpGet("{wateringId}")]
        public IActionResult GET_WATERING_BY_ID(int wateringId)
        {
            var result = wateringService.GET_WATERING_BY_ID(wateringId);

            if (result == null)
                return NotFound("Watering frequency not found");

            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult CREATE_WATERING([FromBody] WateringFrequency watering)
        {
            wateringService.CREATE_WATERING(watering);
            return Ok("Watering frequency created successfully");
        }

        [Authorize(Roles = "Admin")]
        [HttpPut]
        public IActionResult UPDATE_WATERING([FromBody] WateringFrequency watering)
        {
            wateringService.UPDATE_WATERING(watering);
            return Ok("Watering frequency updated successfully");
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{wateringId}")]
        public IActionResult DELETE_WATERING(int wateringId)
        {
            try
            {
                wateringService.DELETE_WATERING(wateringId);
                return Ok("Watering frequency deleted successfully");
            }
            catch (InvalidOperationException exception)
            {
                return BadRequest(exception.Message);
            }
        }
    }
}
