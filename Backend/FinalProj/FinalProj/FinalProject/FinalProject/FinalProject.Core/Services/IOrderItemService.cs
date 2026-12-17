using FinalProject.Core.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject.Core.Services
{
    public interface IOrderItemService
    {
        public List<OrderItem> GetAllOrderItems();


        public void CreateOrderItems(OrderItem orderItem, IDbTransaction transaction);



        public void UpdateOrderItems(OrderItem orderItem);


        public void DeleteOrderItems(int id);


        public OrderItem GetOrderItemsbyID(int id);
        public List<OrderItem> GetOrderItemsByOrderID(int id);
    }
}
