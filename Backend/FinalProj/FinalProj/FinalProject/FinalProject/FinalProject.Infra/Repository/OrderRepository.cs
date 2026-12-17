using Dapper;
using FinalProject.Core.Common;
using FinalProject.Core.DTO;
using FinalProject.Core.Models;
using FinalProject.Core.Repository;
using FinalProject.Infra.Common;
using Microsoft.AspNetCore.Authorization;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject.Infra.Repository
{
    public class OrderRepository : IOrderRepository
    {
        private readonly IDbContext dbContext;

        public OrderRepository(IDbContext _dbContext)
        {
            dbContext = _dbContext;
        }


        public List<Order> GetAllorder()
        {
            return OracleParameters.Query<Order>(dbContext.Connection, "ORDERS_PACKAGE.GetAllORDERS");
        }

        public int CreateOrder(Order order, IDbTransaction transaction)
        {
            var connection = (OracleConnection)dbContext.Connection;
            using var command = connection.CreateCommand();
            command.CommandText = "ORDERS_PACKAGE.CreatORDERS";
            command.CommandType = CommandType.StoredProcedure;
            command.BindByName = true;
            command.Transaction = (OracleTransaction)transaction;

            var idParameter = new OracleParameter("porder_id", OracleDbType.Decimal)
            {
                Direction = ParameterDirection.Output
            };
            command.Parameters.Add(idParameter);
            command.Parameters.Add("pcustomer_name", OracleDbType.Varchar2).Value = order.CustomerName;
            command.Parameters.Add("pPhone", OracleDbType.Varchar2).Value = order.Phone;
            command.Parameters.Add("pdelivery_address", OracleDbType.Varchar2).Value = order.DeliveryAddress;
            command.Parameters.Add("ppayment_method", OracleDbType.Varchar2).Value =
                string.IsNullOrWhiteSpace(order.PaymentMethod) ? "Cash on Delivery" : order.PaymentMethod;
            command.Parameters.Add("ptotal_amount", OracleDbType.Decimal).Value = order.TotalAmount;

            command.ExecuteNonQuery();
            return ((OracleDecimal)idParameter.Value).ToInt32();
        }
        public void UPdateOrder(Order order)
        {
            var parametr = new DynamicParameters();
            parametr.Add("ID", order.OrderId, dbType: DbType.Int32, direction: ParameterDirection.Input);
            parametr.Add("pcustomer_name", order.CustomerName, dbType: DbType.String, direction: ParameterDirection.Input);
            parametr.Add("pPhone", order.Phone, dbType: DbType.String, direction: ParameterDirection.Input);
            parametr.Add("pdelivery_address", order.DeliveryAddress, dbType: DbType.String, direction: ParameterDirection.Input);
            parametr.Add("ppayment_method", order.PaymentMethod, dbType: DbType.String, direction: ParameterDirection.Input);
            dbContext.Connection.Execute("ORDERS_PACKAGE.UpdatORDERS", parametr, commandType: CommandType.StoredProcedure);

        }

        public void UpdateOrderStatus(int id, string status)
        {
            var parametr = new DynamicParameters();

            parametr.Add("ID", id,
                dbType: DbType.Decimal,
                direction: ParameterDirection.Input);

            parametr.Add("pStatus", status,
                dbType: DbType.String,
                direction: ParameterDirection.Input);

            dbContext.Connection.Execute(
                "ORDERS_PACKAGE.UpdateOrderStatus",
                parametr,
                commandType: CommandType.StoredProcedure
            );
        }
        public void deleteOrde(int id)
        {
            var parametr = new DynamicParameters();
            parametr.Add("ID", id, dbType: DbType.Int32, direction: ParameterDirection.Input);
            dbContext.Connection.Execute("ORDERS_PACKAGE.DeletORDERS", parametr, commandType: CommandType.StoredProcedure);
        }

        public Order GETorderbyID(int id)
        {
            return OracleParameters.Query<Order>(
                dbContext.Connection,
                "ORDERS_PACKAGE.GetORDERSByID",
                parameters => parameters.Add("ID", id, OracleDbType.Decimal)).FirstOrDefault()!;
        }

        public Order GETOrderDetailsByNumberOrder(int id)
        {
            var parametr = new OracleParameters();
            parametr.Add("P_ORDERNUMBER_ID", id, OracleDbType.Decimal);
            parametr.AddCursor();
            Order order = null!;
            dbContext.Connection.Query<Order, OrderItem, Order>("GetOrderDetails.GetOrderDetailsbynumberorder",
               (o, oi) =>
               {
                   if (order == null)
                   {
                       order = o;
                   }

                   if (oi != null)
                   {
                       order.OrderItems.Add(oi);
                   }

                   return order;
               },
               parametr, splitOn: "ORDER_ITEM_ID", commandType: CommandType.StoredProcedure);

            return order;
        }

        [Authorize(Roles = "Admin")]
        public DashboardDTO Get_Dashboard_Stats()
        {
            return OracleParameters.Query<DashboardDTO>(
                dbContext.Connection,
                "GET_DASHBOARD_STATS.GET_DASHBOARD").FirstOrDefault()!;
        }
    }
}
