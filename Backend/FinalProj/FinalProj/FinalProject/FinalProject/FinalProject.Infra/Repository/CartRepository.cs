
using FinalProject.Core.Common;
using FinalProject.Core.DTO;
using FinalProject.Core.Models;
using FinalProject.Core.Repository;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System;
using System.Collections.Generic;
using System.Data;

namespace FinalProject.Infra.Repository
{
    public class CartRepository : ICartRepository
    {
        private readonly IDbContext dbContext;

        public CartRepository(IDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        private OracleConnection GetConnection()
        {
            return dbContext.Connection as OracleConnection
                ?? throw new InvalidOperationException(
                    "IDbContext must provide an OracleConnection.");
        }

        private CartOperationResult ExecuteCartProcedure(
            string procedureName,
            int customerId,
            int? productId = null,
            int? quantity = null)
        {
            var connection = GetConnection();
            bool shouldClose = connection.State != ConnectionState.Open;

            try
            {
                if (shouldClose)
                    connection.Open();

                using var command = connection.CreateCommand();

                command.CommandText = procedureName;
                command.CommandType = CommandType.StoredProcedure;
                command.BindByName = true;

                command.Parameters.Add(
                    "p_customer_id",
                    OracleDbType.Decimal
                ).Value = customerId;

                if (productId.HasValue)
                {
                    command.Parameters.Add(
                        "p_product_id",
                        OracleDbType.Decimal
                    ).Value = productId.Value;
                }

                if (quantity.HasValue)
                {
                    command.Parameters.Add(
                        "p_quantity",
                        OracleDbType.Decimal
                    ).Value = quantity.Value;
                }

                var statusParameter = new OracleParameter(
                    "p_status",
                    OracleDbType.Decimal
                )
                {
                    Direction = ParameterDirection.Output
                };

                var messageParameter = new OracleParameter(
                    "p_message",
                    OracleDbType.Varchar2,
                    4000
                )
                {
                    Direction = ParameterDirection.Output
                };

                command.Parameters.Add(statusParameter);
                command.Parameters.Add(messageParameter);

                command.ExecuteNonQuery();

                return new CartOperationResult
                {
                    Status = Convert.ToInt32(statusParameter.Value.ToString()),
                    Message = messageParameter.Value?.ToString()
                };
            }
            finally
            {
                if (shouldClose && connection.State == ConnectionState.Open)
                    connection.Close();
            }
        }

        public CartOperationResult AddItem(
            int customerId,
            int productId,
            int quantity)
        {
            return ExecuteCartProcedure(
                "CART_PACKAGE.ADD_ITEM",
                customerId,
                productId,
                quantity
            );
        }

        public CartOperationResult SetQuantity(
            int customerId,
            int productId,
            int quantity)
        {
            return ExecuteCartProcedure(
                "CART_PACKAGE.SET_QUANTITY",
                customerId,
                productId,
                quantity
            );
        }

        public CartOperationResult RemoveItem(
            int customerId,
            int productId)
        {
            return ExecuteCartProcedure(
                "CART_PACKAGE.REMOVE_ITEM",
                customerId,
                productId
            );
        }

        public CartOperationResult ClearCart(int customerId)
        {
            return ExecuteCartProcedure(
                "CART_PACKAGE.CLEAR_CART",
                customerId
            );
        }

        public List<CartItemResponse> GetCart(int customerId)
        {
            var cartItems = new List<CartItemResponse>();
            var connection = GetConnection();

            bool shouldClose = connection.State != ConnectionState.Open;

            try
            {
                if (shouldClose)
                    connection.Open();

                using var command = connection.CreateCommand();

                command.CommandText = "CART_PACKAGE.GET_CART";
                command.CommandType = CommandType.StoredProcedure;
                command.BindByName = true;

                command.Parameters.Add(
                    "p_customer_id",
                    OracleDbType.Decimal
                ).Value = customerId;

                var cursorParameter = new OracleParameter(
                    "p_result",
                    OracleDbType.RefCursor
                )
                {
                    Direction = ParameterDirection.Output
                };

                command.Parameters.Add(cursorParameter);

                command.ExecuteNonQuery();

                using OracleDataReader reader =
                    ((OracleRefCursor)cursorParameter.Value).GetDataReader();

                while (reader.Read())
                {
                    cartItems.Add(new CartItemResponse
                    {
                        ProductId = Convert.ToDecimal(reader["PRODUCT_ID"]),
                        Name = reader["NAME"]?.ToString(),
                        ImageUrl = reader["IMAGE_URL"]?.ToString(),
                        Price = Convert.ToDecimal(reader["PRICE"]),
                        Quantity = Convert.ToDecimal(reader["QUANTITY"]),
                        LineTotal = Convert.ToDecimal(reader["LINE_TOTAL"]),
                        Stock = Convert.ToDecimal(reader["STOCK"]),
                        IsAvailable = Convert.ToDecimal(reader["IS_AVAILABLE"])
                    });
                }

                return cartItems;
            }
            finally
            {
                if (shouldClose && connection.State == ConnectionState.Open)
                    connection.Close();
            }
        }

        public decimal GetCartTotal(int customerId)
        {
            return ExecuteCartFunction(
                "CART_PACKAGE.GET_CART_TOTAL",
                customerId
            );
        }

        public decimal GetCartCount(int customerId)
        {
            return ExecuteCartFunction(
                "CART_PACKAGE.GET_CART_COUNT",
                customerId
            );
        }

        private decimal ExecuteCartFunction(
            string functionName,
            int customerId)
        {
            var connection = GetConnection();
            bool shouldClose = connection.State != ConnectionState.Open;

            try
            {
                if (shouldClose)
                    connection.Open();

                using var command = connection.CreateCommand();

                command.CommandText =
                    $"BEGIN :p_result := {functionName}(:p_customer_id); END;";

                command.CommandType = CommandType.Text;
                command.BindByName = true;

                command.Parameters.Add(
                    "p_result",
                    OracleDbType.Decimal
                ).Direction = ParameterDirection.ReturnValue;

                command.Parameters.Add(
                    "p_customer_id",
                    OracleDbType.Decimal
                ).Value = customerId;

                command.ExecuteNonQuery();

                return Convert.ToDecimal(
                    command.Parameters["p_result"].Value.ToString()
                );
            }
            finally
            {
                if (shouldClose && connection.State == ConnectionState.Open)
                    connection.Close();
            }
        }
    }
}
