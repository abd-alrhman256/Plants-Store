using FinalProject.Core.Models;
using FinalProject.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderItemController : ControllerBase
    {
        private readonly IOrderItemService iservice_IteamOrder;

        public OrderItemController(IOrderItemService _iservice_IteamOrder)
        {
            iservice_IteamOrder = _iservice_IteamOrder;
        }
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public List<OrderItem> GetAllOrderItems()
        {
            return iservice_IteamOrder.GetAllOrderItems();
        }



        [HttpPut]
        public void UpdateOrderItems(OrderItem orderItem)
        {
            iservice_IteamOrder.UpdateOrderItems(orderItem);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete]
        public void DeleteOrderItems(int id)
        {
            iservice_IteamOrder.DeleteOrderItems(id);
        }

        [HttpGet]
        [Route("Getbyid")]
        public OrderItem GetOrderItemsbyID(int id)
        {
            return iservice_IteamOrder.GetOrderItemsbyID(id);
        }
        [HttpGet]
        [Route("Getbyorderid")]
        public List<OrderItem> GetOrderItemsByOrderID(int id)
        {
            return iservice_IteamOrder.GetOrderItemsByOrderID(id);
        }
    }
}
