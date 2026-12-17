using FinalProject.Core.Models;
using FinalProject.Core.Repository;
using FinalProject.Core.Services;
using Oracle.ManagedDataAccess.Client;

namespace FinalProject.Infra.Services
{
    public class Customer_Service : ICustomer_Service
    {
        private readonly ICustomer_Repository customerRepository;

        public Customer_Service(ICustomer_Repository customerRepository)
        {
            this.customerRepository = customerRepository;
        }

        public List<Customer> GET_ALL_CUSTOMERS()
        {
            return customerRepository.GET_ALL_CUSTOMERS();
        }

        public Customer? GET_CUSTOMER_BY_ID(int customerId)
        {
            return customerRepository.GET_CUSTOMER_BY_ID(customerId);
        }

        public void CREATE_CUSTOMER(Customer customer)
        {
            customerRepository.CREATE_CUSTOMER(customer);
        }

        public void UPDATE_CUSTOMER(Customer customer)
        {
            customerRepository.UPDATE_CUSTOMER(customer);
        }

        public void DELETE_CUSTOMER(int customerId)
        {
            try
            {
                customerRepository.DELETE_CUSTOMER(customerId);
            }
            catch (OracleException exception) when (exception.Number == 20001)
            {
                throw new InvalidOperationException("Cannot delete a customer that still has a cart.");
            }
        }
    }
}
