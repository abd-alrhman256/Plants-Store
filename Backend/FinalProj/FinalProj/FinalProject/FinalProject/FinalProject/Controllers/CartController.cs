
using FinalProject.Core.DTO;
using FinalProject.Core.IService;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly ICartService cartService;

        public CartController(ICartService cartService)
        {
            this.cartService = cartService;
        }

        // GET: api/Cart/5
        [HttpGet("{customerId}")]
        public IActionResult GetCart(int customerId)
        {
            var cart = cartService.GetCart(customerId);
            return Ok(cart);
        }

        // POST: api/Cart/5/items
        [HttpPost("{customerId}/items")]
        public IActionResult AddItem(
            int customerId,
            [FromBody] CartItemRequest request)
        {
            var result = cartService.AddItem(
                customerId,
                request.ProductId,
                request.Quantity
            );

            if (result.Status == 0)
                return Ok(result);

            if (result.Status == 1)
                return NotFound(result);

            if (result.Status == 4)
                return StatusCode(500, result);

            return BadRequest(result);
        }

        // PUT: api/Cart/5/items
        [HttpPut("{customerId}/items")]
        public IActionResult SetQuantity(
            int customerId,
            [FromBody] CartItemRequest request)
        {
            var result = cartService.SetQuantity(
                customerId,
                request.ProductId,
                request.Quantity
            );

            if (result.Status == 0)
                return Ok(result);

            if (result.Status == 1)
                return NotFound(result);

            if (result.Status == 4)
                return StatusCode(500, result);

            return BadRequest(result);
        }

        // DELETE: api/Cart/5/items/10
        [HttpDelete("{customerId}/items/{productId}")]
        public IActionResult RemoveItem(
            int customerId,
            int productId)
        {
            var result = cartService.RemoveItem(
                customerId,
                productId
            );

            if (result.Status == 0)
                return Ok(result);

            if (result.Status == 1)
                return NotFound(result);

            return StatusCode(500, result);
        }

        // DELETE: api/Cart/5/clear
        [HttpDelete("{customerId}/clear")]
        public IActionResult ClearCart(int customerId)
        {
            var result = cartService.ClearCart(customerId);

            if (result.Status == 0)
                return Ok(result);

            return StatusCode(500, result);
        }

        // GET: api/Cart/5/total
        [HttpGet("{customerId}/total")]
        public IActionResult GetCartTotal(int customerId)
        {
            var total = cartService.GetCartTotal(customerId);
            return Ok(new { Total = total });
        }

        // GET: api/Cart/5/count
        [HttpGet("{customerId}/count")]
        public IActionResult GetCartCount(int customerId)
        {
            var count = cartService.GetCartCount(customerId);
            return Ok(new { Count = count });
        }
    }
}
