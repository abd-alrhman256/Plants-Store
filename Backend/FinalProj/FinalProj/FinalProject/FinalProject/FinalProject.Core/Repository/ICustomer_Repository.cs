using FinalProject.Core.Models;

namespace FinalProject.Core.Repository
{
    public interface ICustomer_Repository
    {
        List<Customer> GET_ALL_CUSTOMERS();

        Customer? GET_CUSTOMER_BY_ID(int customerId);

        void CREATE_CUSTOMER(Customer customer);

        void UPDATE_CUSTOMER(Customer customer);

        void DELETE_CUSTOMER(int customerId);
    }
}
