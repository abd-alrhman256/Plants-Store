using FinalProject.Core.Common;
using FinalProject.Core.DTO;
using FinalProject.Core.Models;
using FinalProject.Core.Repository;
using FinalProject.Core.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject.Infra.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository reposrtryOrder;
        private readonly IOrderItemRepository reposrtyItemorder;
        private IDbContext DbContext;

        public OrderService(IOrderRepository _reposrtryOrder, IOrderItemRepository _reposrtyItemorder, IDbContext _DbContext)
        {
            reposrtryOrder = _reposrtryOrder;
            reposrtyItemorder = _reposrtyItemorder;
            DbContext = _DbContext;
        }

        public List<Order> GetAllorder()
        {
            return reposrtryOrder.GetAllorder();
        }
        public int CreateOrder(Order order, List<OrderItem> items)
        {
            using var transction = DbContext.Connection.BeginTransaction();
            try
            {
                int orderid = reposrtryOrder.CreateOrder(order, transction);
                foreach (var item in items)
                {
                    item.OrderId = orderid;
                    reposrtyItemorder.CreateOrderItems(item, transction);
                }
                transction.Commit();
                return orderid;
            }
            catch
            {
                transction.Rollback();
                throw;
            }
        }

        public void UPdateOrder(Order order)
        {
            reposrtryOrder.UPdateOrder(order);
        }

        public void UpdateOrderStatus(int id, string status)
        {
            string[] allowedStatuses = { "Pending", "Confirmed", "Shipped", "Delivered", "Cancelled" };
            var validStatus = allowedStatuses.FirstOrDefault(s => s.Equals(status?.Trim(), StringComparison.OrdinalIgnoreCase));
            if (validStatus == null)
            {
                throw new ArgumentException("Invalid Order Status");
            }

            var order = reposrtryOrder.GETorderbyID(id);

            if (order == null)
            {
                throw new KeyNotFoundException("Order Not Found");
            }

            reposrtryOrder.UpdateOrderStatus(id, validStatus);

        }

        public void deleteOrde(int id)
        {
            reposrtryOrder.deleteOrde(id);
        }

        public Order GETorderbyID(int id)
        {
            return reposrtryOrder.GETorderbyID(id);
        }

        public Order GETOrderDetailsByNumberOrder(int id)
        {
            return reposrtryOrder.GETOrderDetailsByNumberOrder(id);
        }

        public void CancelOrder(int id)
        {
            UpdateOrderStatus(id, "Cancelled");
        }

        public DashboardDTO Get_Dashboard_Stats()
        {
            return reposrtryOrder.Get_Dashboard_Stats();
        }
    }
}
