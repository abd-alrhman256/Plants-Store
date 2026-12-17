
using FinalProject.Core.DTO;
using FinalProject.Core.Models;
using System.Collections.Generic;

namespace FinalProject.Core.IService
{
    public interface IAdminService
    {
        List<Admin> GetAllAdmin();

        void CreateAdmin(Admin admin);

        void UpdateAdmin(Admin admin);

        bool UpdatAdminPassword(
            int id,
            string oldPassword,
            string newPassword);

        void DeleteAdmin(int id);

        Admin GetAdminbyID(int id);

        Admin GetAdminByUsername(string username);

        AdminLoginResponse LoignAdmin(
            string username,
            string password);
    }
}
