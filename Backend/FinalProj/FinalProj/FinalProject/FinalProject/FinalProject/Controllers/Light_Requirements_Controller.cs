using FinalProject.Core.Models;
using FinalProject.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Light_Requirements_Controller : ControllerBase
    {
        private readonly ILight_Requirements_Service lightService;

        public Light_Requirements_Controller(ILight_Requirements_Service service)
        {
            lightService = service;
        }

        [HttpGet]
        public IActionResult GET_ALL_LIGHTS()
        {
            return Ok(lightService.GET_ALL_LIGHTS());
        }

        [HttpGet("{lightId}")]
        public IActionResult GET_LIGHT_BY_ID(int lightId)
        {
            var result = lightService.GET_LIGHT_BY_ID(lightId);

            if (result == null)
                return NotFound("Light requirement not found");

            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult CREATE_LIGHT([FromBody] LightRequirement light)
        {
            lightService.CREATE_LIGHT(light);
            return Ok("Light requirement created successfully");
        }

        [Authorize(Roles = "Admin")]
        [HttpPut]
        public IActionResult UPDATE_LIGHT([FromBody] LightRequirement light)
        {
            lightService.UPDATE_LIGHT(light);
            return Ok("Light requirement updated successfully");
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{lightId}")]
        public IActionResult DELETE_LIGHT(int lightId)
        {
            try
            {
                lightService.DELETE_LIGHT(lightId);
                return Ok("Light requirement deleted successfully");
            }
            catch (InvalidOperationException exception)
            {
                return BadRequest(exception.Message);
            }
        }
    }
}
