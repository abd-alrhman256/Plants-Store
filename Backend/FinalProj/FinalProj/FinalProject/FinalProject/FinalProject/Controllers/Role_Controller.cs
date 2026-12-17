using FinalProject.Core.Models;
using FinalProject.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class Role_Controller : ControllerBase
    {
        private readonly IRole_Service roleService;

        public Role_Controller(IRole_Service service)
        {
            roleService = service;
        }

        [HttpGet]
        public IActionResult GET_ALL_ROLES()
        {
            return Ok(roleService.GET_ALL_ROLES());
        }

        [HttpGet("{roleId}")]
        public IActionResult GET_ROLE_BY_ID(int roleId)
        {
            var result = roleService.GET_ROLE_BY_ID(roleId);

            if (result == null)
                return NotFound("Role not found");

            return Ok(result);
        }

        [HttpPost]
        public IActionResult CREATE_ROLE([FromBody] Role role)
        {
            roleService.CREATE_ROLE(role);
            return Ok("Role created successfully");
        }

        [HttpPut]
        public IActionResult UPDATE_ROLE([FromBody] Role role)
        {
            roleService.UPDATE_ROLE(role);
            return Ok("Role updated successfully");
        }

        [HttpDelete("{roleId}")]
        public IActionResult DELETE_ROLE(int roleId)
        {
            try
            {
                roleService.DELETE_ROLE(roleId);
                return Ok("Role deleted successfully");
            }
            catch (InvalidOperationException exception)
            {
                return BadRequest(exception.Message);
            }
        }
    }
}
