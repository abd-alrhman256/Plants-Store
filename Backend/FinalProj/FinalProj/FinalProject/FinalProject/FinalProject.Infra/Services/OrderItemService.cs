using FinalProject.Core.Models;
using FinalProject.Core.Repository;
using FinalProject.Core.Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject.Infra.Services
{
    public class OrderItemService : IOrderItemService
    {
        private readonly IOrderItemRepository reposrtyItemorder;

        public OrderItemService(IOrderItemRepository _reposrtyItemorder)
        {
            reposrtyItemorder = _reposrtyItemorder;
        }

        public List<OrderItem> GetAllOrderItems()
        {
            return reposrtyItemorder.GetAllOrderItems();
        }

        public void CreateOrderItems(OrderItem orderItem, IDbTransaction transaction)
        {
            reposrtyItemorder.CreateOrderItems(orderItem, transaction);
        }

        public void UpdateOrderItems(OrderItem orderItem)
        {
            reposrtyItemorder.UpdateOrderItems(orderItem);
        }

        public void DeleteOrderItems(int id)
        {
            reposrtyItemorder.DeleteOrderItems(id);
        }

        public OrderItem GetOrderItemsbyID(int id)
        {
            return reposrtyItemorder.GetOrderItemsbyID(id);
        }

        public List<OrderItem> GetOrderItemsByOrderID(int id)
        {
            return reposrtyItemorder.GetOrderItemsByOrderID(id);
        }
    }
}
