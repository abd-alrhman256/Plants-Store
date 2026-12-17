using Dapper;
using FinalProject.Core.Common;
using FinalProject.Core.Models;
using FinalProject.Core.Repository;
using FinalProject.Infra.Common;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject.Infra.Repository
{
    public class OrderItemRepository : IOrderItemRepository
    {
        private readonly IDbContext dbContext;

        public OrderItemRepository(IDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        public List<OrderItem> GetAllOrderItems()
        {
            return OracleParameters.Query<OrderItem>(dbContext.Connection, "ORDER_ITEMS_PACKAGE.GetAllORDER_ITEMS");
        }

        public void CreateOrderItems(OrderItem orderItem, IDbTransaction transaction)
        {
            var parametr = new DynamicParameters();
            parametr.Add("porder_id", orderItem.OrderId, dbType: DbType.Int32, direction: ParameterDirection.Input);
            parametr.Add("pproduct_id", orderItem.ProductId, dbType: DbType.Int32, direction: ParameterDirection.Input);
            parametr.Add("pquantity", orderItem.Quantity, dbType: DbType.Int32, direction: ParameterDirection.Input);
            parametr.Add("punit_price", orderItem.UnitPrice, dbType: DbType.Int32, direction: ParameterDirection.Input);
            dbContext.Connection.Execute("ORDER_ITEMS_PACKAGE.CreatORDER_ITEMS", parametr, transaction: transaction, commandType: CommandType.StoredProcedure);

        }

        public void UpdateOrderItems(OrderItem orderItem)
        {
            var parametr = new DynamicParameters();
            parametr.Add("ID", orderItem.OrderItemId, dbType: DbType.Int32, direction: ParameterDirection.Input);
            parametr.Add("porder_id", orderItem.OrderId, dbType: DbType.Int32, direction: ParameterDirection.Input);
            parametr.Add("pproduct_id", orderItem.ProductId, dbType: DbType.Int32, direction: ParameterDirection.Input);
            parametr.Add("pquantity", orderItem.Quantity, dbType: DbType.Int32, direction: ParameterDirection.Input);
            parametr.Add("punit_price", orderItem.UnitPrice, dbType: DbType.Int32, direction: ParameterDirection.Input);
            parametr.Add("pline_total", orderItem.LineTotal, dbType: DbType.Int32, direction: ParameterDirection.Input);
            dbContext.Connection.Execute("ORDER_ITEMS_PACKAGE.UpdatORDER_ITEMS", parametr, commandType: CommandType.StoredProcedure);
        }

        public void DeleteOrderItems(int id)
        {
            var parametr = new DynamicParameters();
            parametr.Add("ID", id, dbType: DbType.Int32, direction: ParameterDirection.Input);
            dbContext.Connection.Execute("ORDER_ITEMS_PACKAGE.DeletORDER_ITEMS", parametr, commandType: CommandType.StoredProcedure);
        }

        public OrderItem GetOrderItemsbyID(int id)
        {
            return OracleParameters.Query<OrderItem>(
                dbContext.Connection,
                "ORDER_ITEMS_PACKAGE.GetORDER_ITEMSByID",
                parameters => parameters.Add("ID", id, OracleDbType.Decimal)).FirstOrDefault()!;
        }
        public List<OrderItem> GetOrderItemsByOrderID(int id)
        {
            return OracleParameters.Query<OrderItem>(
                dbContext.Connection,
                "ORDER_ITEMS_PACKAGE.GetOrderItemsByOrderID",
                parameters => parameters.Add("ID", id, OracleDbType.Decimal));
        }
    }
}
