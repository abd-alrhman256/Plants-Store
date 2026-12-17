using FinalProject.Core.Models;
using FinalProject.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class Inventory_Controller : ControllerBase
    {
        private readonly IInventory_Service inventoryService;

        public Inventory_Controller(IInventory_Service service)
        {
            inventoryService = service;
        }

        [HttpGet]
        public IActionResult GET_ALL_INVENTORY()
        {
            return Ok(inventoryService.GET_ALL_INVENTORY());
        }

        [HttpGet("byProduct/{productId}")]
        public IActionResult GET_INVENTORY_BY_PRODUCT_ID(int productId)
        {
            var result = inventoryService.GET_INVENTORY_BY_PRODUCT_ID(productId);

            if (result == null)
                return NotFound("Inventory not found");

            return Ok(result);
        }

        [HttpPost]
        public IActionResult CREATE_INVENTORY([FromBody] Inventory inventory)
        {
            inventoryService.CREATE_INVENTORY(inventory);
            return Ok("Inventory created successfully");
        }

        [HttpPut]
        public IActionResult UPDATE_INVENTORY([FromBody] Inventory inventory)
        {
            inventoryService.UPDATE_INVENTORY(inventory);
            return Ok("Inventory updated successfully");
        }

        [HttpDelete("{inventoryId}")]
        public IActionResult DELETE_INVENTORY(int inventoryId)
        {
            inventoryService.DELETE_INVENTORY(inventoryId);
            return Ok("Inventory deleted successfully");
        }
    }
}
