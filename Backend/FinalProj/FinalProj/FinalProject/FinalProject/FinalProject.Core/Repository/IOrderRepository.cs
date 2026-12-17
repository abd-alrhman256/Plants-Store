using FinalProject.Core.DTO;
using FinalProject.Core.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject.Core.Repository
{
    public interface IOrderRepository
    {
        public List<Order> GetAllorder();
        public int CreateOrder(Order order, IDbTransaction transaction);

        public void UPdateOrder(Order order);

        public void deleteOrde(int id);

        public Order GETorderbyID(int id);
        public Order GETOrderDetailsByNumberOrder(int id);
        public void UpdateOrderStatus(int id, string status);

        public DashboardDTO Get_Dashboard_Stats();
    }
}
