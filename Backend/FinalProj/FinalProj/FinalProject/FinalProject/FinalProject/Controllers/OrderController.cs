using FinalProject.Core.Models;
using FinalProject.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService iservicOrder;

        public OrderController(IOrderService _iservicOrder)
        {
            iservicOrder = _iservicOrder;
        }
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public List<Order> GetAllorder()
        {
            return iservicOrder.GetAllorder();
        }
        [HttpPost]
        public IActionResult Creatorder([FromBody] Order order)
        {
            var orderid = iservicOrder.CreateOrder(order, order.OrderItems.ToList());
            return Ok(orderid);
        }

        [HttpPut]
        public void UPdateOrder(Order order)
        {
            iservicOrder.UPdateOrder(order);
        }
        [HttpPut]
        [Route("UpdatStatus")]
        [Authorize(Roles = "Admin")]
        public void UpdateOrderStatus(int id, string status)
        {
            iservicOrder.UpdateOrderStatus(id, status);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete]
        public void deleteOrde(int id)
        {
            iservicOrder.deleteOrde(id);
        }

        [HttpGet]
        [Route("Getbyid")]
        public Order GETorderbyID(int id)
        {
            return iservicOrder.GETorderbyID(id);
        }
        [HttpGet]
        [Route("Getbynumberorder")]
        public Order GETOrderDetailsByNumberOrder(int id)
        {
            return iservicOrder.GETOrderDetailsByNumberOrder(id);
        }


        [HttpPut("CancelOrder/{id}")]
        public IActionResult CancelOrder(int id)
        {
            try
            {
                iservicOrder.CancelOrder(id);
                return Ok("Order Cancelled Successfully");
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet]
        [Route("GetDashboard")]
        [Authorize(Roles = "Admin")]
        public IActionResult GetDashboardStats()
        {
            var result = iservicOrder.Get_Dashboard_Stats();

            if (result == null)
                return NotFound();

            return Ok(result);
        }
    }
}
