using FinalProject.Core.DTO;
using FinalProject.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject.Core.Services
{
    public interface IOrderService
    {
        public List<Order> GetAllorder();

        public int CreateOrder(Order order, List<OrderItem> items);

        public void UPdateOrder(Order order);
        public void UpdateOrderStatus(int id, string status);

        public void deleteOrde(int id);


        public Order GETorderbyID(int id);

        public Order GETOrderDetailsByNumberOrder(int id);

        public void CancelOrder(int id);

        public DashboardDTO Get_Dashboard_Stats();
    }
}
