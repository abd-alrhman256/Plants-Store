using FinalProject.Core.Common;
using FinalProject.Core.Models;
using FinalProject.Core.Repository;
using FinalProject.Infra.Common;
using Oracle.ManagedDataAccess.Client;

namespace FinalProject.Infra.Repository
{
    public class Customer_Repository : ICustomer_Repository
    {
        private readonly IDbContext dbContext;

        public Customer_Repository(IDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public List<Customer> GET_ALL_CUSTOMERS()
        {
            return OracleParameters.Query<Customer>(
                dbContext.Connection,
                "CUSTOMER_PACKAGE.GET_ALL_CUSTOMERS");
        }

        public Customer? GET_CUSTOMER_BY_ID(int customerId)
        {
            return OracleParameters.Query<Customer>(
                dbContext.Connection,
                "CUSTOMER_PACKAGE.GET_CUSTOMER_BY_ID",
                parameters => parameters.Add("P_CUSTOMER_ID", customerId, OracleDbType.Decimal))
                .FirstOrDefault();
        }

        public void CREATE_CUSTOMER(Customer customer)
        {
            OracleParameters.Execute(
                dbContext.Connection,
                "CUSTOMER_PACKAGE.CREATE_CUSTOMER",
                parameters =>
                {
                    parameters.Add("P_FULL_NAME", customer.FullName, OracleDbType.Varchar2);
                    parameters.Add("P_EMAIL", customer.Email, OracleDbType.Varchar2);
                    parameters.Add("P_PASSWORD_HASH", customer.PasswordHash, OracleDbType.Varchar2);
                    parameters.Add("P_PHONE", customer.Phone, OracleDbType.Varchar2);
                    parameters.Add("P_ADDRESS", customer.Address, OracleDbType.Varchar2);
                    parameters.Add("P_IS_ACTIVE", customer.IsActive == false ? 0 : 1, OracleDbType.Int32);
                });
        }

        public void UPDATE_CUSTOMER(Customer customer)
        {
            OracleParameters.Execute(
                dbContext.Connection,
                "CUSTOMER_PACKAGE.UPDATE_CUSTOMER",
                parameters =>
                {
                    parameters.Add("P_CUSTOMER_ID", customer.CustomerId, OracleDbType.Decimal);
                    parameters.Add("P_FULL_NAME", customer.FullName, OracleDbType.Varchar2);
                    parameters.Add("P_EMAIL", customer.Email, OracleDbType.Varchar2);
                    parameters.Add("P_PHONE", customer.Phone, OracleDbType.Varchar2);
                    parameters.Add("P_ADDRESS", customer.Address, OracleDbType.Varchar2);
                    parameters.Add("P_IS_ACTIVE", customer.IsActive == false ? 0 : 1, OracleDbType.Int32);
                });
        }

        public void DELETE_CUSTOMER(int customerId)
        {
            OracleParameters.Execute(
                dbContext.Connection,
                "CUSTOMER_PACKAGE.DELETE_CUSTOMER",
                parameters => parameters.Add("P_CUSTOMER_ID", customerId, OracleDbType.Decimal));
        }
    }
}
