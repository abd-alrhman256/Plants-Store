using FinalProject.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject.Core.Repository
{
    public interface IAdminRepository
    {
        public List<Admin> GetAllAdmin();
        public void CreateAdmin(Admin admin);

        public void UpdateAdmin(Admin admin);
        public void UpdatAdminPassword(Admin admin);


        public void DeleteAdmin(int id);

        public Admin GetAdminbyID(int id);

        public Admin GetAdminByUsername(string username);
    }
}
