using FinalProject.Core.IService;
using FinalProject.Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService iserviceAdmin;

        public AdminController(IAdminService _iserviceAdmin)
        {
            iserviceAdmin = _iserviceAdmin;
        }

        [HttpGet]
        public List<Admin> GetAllAdmin()
        {
            return iserviceAdmin.GetAllAdmin();
        }

        [HttpPost]
        public void CreateAdmin(Admin admin)
        {
            iserviceAdmin.CreateAdmin(admin);
        }

        [HttpPut]
        public void UpdateAdmin(Admin admin)
        {
            iserviceAdmin.UpdateAdmin(admin);
        }
        [HttpPut]
        [Route("Updetpassword")]
        public IActionResult UpdatAdminPassword(int id, string oldPassword, string newPassword)
        {
            var reslut = iserviceAdmin.UpdatAdminPassword(id, oldPassword, newPassword);

            if (!reslut)
            {
                return BadRequest("Old password is incorrect or Admin not found");
            }
            return Ok(reslut);
        }

        [HttpDelete]
        public void DeleteAdmin(int id)
        {
            iserviceAdmin.DeleteAdmin(id);
        }

        [HttpGet]
        [Route("GetbyID")]
        public Admin GetAdminbyID(int id)
        {
            return iserviceAdmin.GetAdminbyID(id);
        }
        [HttpGet]
        [Route("Getbyusername")]
        public Admin GetAdminByUsername(string username)
        {
            return iserviceAdmin.GetAdminByUsername(username);
        }
        [AllowAnonymous]
        [HttpPost("Login")]
        public IActionResult Login(string username, string password)
        {
            var admin = iserviceAdmin.LoignAdmin(username, password);

            if (admin == null)
            {
                return Unauthorized("Invalid username or password");
            }

            return Ok(admin);
        }
    }
}
