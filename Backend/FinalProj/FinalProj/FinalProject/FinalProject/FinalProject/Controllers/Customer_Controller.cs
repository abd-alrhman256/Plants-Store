using FinalProject.Core.Models;
using FinalProject.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Customer_Controller : ControllerBase
    {
        private readonly ICustomer_Service customerService;

        public Customer_Controller(ICustomer_Service service)
        {
            customerService = service;
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult GET_ALL_CUSTOMERS()
        {
            return Ok(customerService.GET_ALL_CUSTOMERS());
        }

        [HttpGet("{customerId}")]
        public IActionResult GET_CUSTOMER_BY_ID(int customerId)
        {
            var result = customerService.GET_CUSTOMER_BY_ID(customerId);

            if (result == null)
                return NotFound("Customer not found");

            return Ok(result);
        }

        [HttpPost]
        public IActionResult CREATE_CUSTOMER([FromBody] Customer customer)
        {
            customerService.CREATE_CUSTOMER(customer);
            return Ok("Customer created successfully");
        }

        [Authorize(Roles = "Admin")]
        [HttpPut]
        public IActionResult UPDATE_CUSTOMER([FromBody] Customer customer)
        {
            customerService.UPDATE_CUSTOMER(customer);
            return Ok("Customer updated successfully");
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{customerId}")]
        public IActionResult DELETE_CUSTOMER(int customerId)
        {
            try
            {
                customerService.DELETE_CUSTOMER(customerId);
                return Ok("Customer deleted successfully");
            }
            catch (InvalidOperationException exception)
            {
                return BadRequest(exception.Message);
            }
        }
    }
}
