using FinalProject.Core.Common;
using FinalProject.Core.Models;
using FinalProject.Core.Repository;
using FinalProject.Infra.Common;
using Oracle.ManagedDataAccess.Client;

namespace FinalProject.Infra.Repository
{
    public class Inventory_Repository : IInventory_Repository
    {
        private readonly IDbContext dbContext;

        public Inventory_Repository(IDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public List<Inventory> GET_ALL_INVENTORY()
        {
            return OracleParameters.Query<Inventory>(
                dbContext.Connection,
                "INVENTORY_PACKAGE.GET_ALL_INVENTORY");
        }

        public Inventory? GET_INVENTORY_BY_PRODUCT_ID(int productId)
        {
            return OracleParameters.Query<Inventory>(
                dbContext.Connection,
                "INVENTORY_PACKAGE.GET_INVENTORY_BY_PRODUCT_ID",
                parameters => parameters.Add("P_PRODUCT_ID", productId, OracleDbType.Decimal))
                .FirstOrDefault();
        }

        public void CREATE_INVENTORY(Inventory inventory)
        {
            OracleParameters.Execute(
                dbContext.Connection,
                "INVENTORY_PACKAGE.CREATE_INVENTORY",
                parameters =>
                {
                    parameters.Add("P_PRODUCT_ID", inventory.ProductId, OracleDbType.Decimal);
                    parameters.Add("P_QUANTITY", inventory.Quantity, OracleDbType.Decimal);
                    parameters.Add("P_REORDER_LEVEL", inventory.ReorderLevel, OracleDbType.Decimal);
                });
        }

        public void UPDATE_INVENTORY(Inventory inventory)
        {
            OracleParameters.Execute(
                dbContext.Connection,
                "INVENTORY_PACKAGE.UPDATE_INVENTORY",
                parameters =>
                {
                    parameters.Add("P_PRODUCT_ID", inventory.ProductId, OracleDbType.Decimal);
                    parameters.Add("P_QUANTITY", inventory.Quantity, OracleDbType.Decimal);
                    parameters.Add("P_REORDER_LEVEL", inventory.ReorderLevel, OracleDbType.Decimal);
                });
        }

        public void DELETE_INVENTORY(int inventoryId)
        {
            OracleParameters.Execute(
                dbContext.Connection,
                "INVENTORY_PACKAGE.DELETE_INVENTORY",
                parameters => parameters.Add("P_INVENTORY_ID", inventoryId, OracleDbType.Decimal));
        }
    }
}
