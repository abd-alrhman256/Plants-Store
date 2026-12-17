
using FinalProject.Core.Common;
using FinalProject.Core.DTO;

using FinalProject.Core.IService;
using FinalProject.Core.Models;
using FinalProject.Core.Repository;
using FinalProject.Core.Services;
using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;

namespace FinalProject.Infra.Services
{
    public class AdminService : IAdminService
    {
        private readonly IAdminRepository adminRepository;
        private readonly PasswordHasher<Admin> hasher =
            new PasswordHasher<Admin>();
        private readonly IJwtService _jwtService;

        public AdminService(
            IAdminRepository adminRepository,
            IJwtService jwtService)
        {
            this.adminRepository = adminRepository;
            _jwtService = jwtService;
        }

        public List<Admin> GetAllAdmin()
        {
            return adminRepository.GetAllAdmin();
        }

        public void CreateAdmin(Admin admin)
        {
            admin.PasswordHash =
                hasher.HashPassword(admin, admin.PasswordHash);

            adminRepository.CreateAdmin(admin);
        }

        public void UpdateAdmin(Admin admin)
        {
            adminRepository.UpdateAdmin(admin);
        }

        public bool UpdatAdminPassword(
            int id,
            string oldPassword,
            string newPassword)
        {
            var admin = adminRepository.GetAdminbyID(id);

            if (admin == null)
                return false;

            var result = hasher.VerifyHashedPassword(
                admin,
                admin.PasswordHash,
                oldPassword
            );

            if (result == PasswordVerificationResult.Failed)
                return false;

            admin.PasswordHash =
                hasher.HashPassword(admin, newPassword);

            adminRepository.UpdatAdminPassword(admin);

            return true;
        }

        public void DeleteAdmin(int id)
        {
            adminRepository.DeleteAdmin(id);
        }

        public Admin GetAdminbyID(int id)
        {
            return adminRepository.GetAdminbyID(id);
        }

        public Admin GetAdminByUsername(string username)
        {
            return adminRepository.GetAdminByUsername(username);
        }

        public AdminLoginResponse LoignAdmin(
            string username,
            string password)
        {
            Admin admin =
                adminRepository.GetAdminByUsername(username);

            if (admin == null)
                return null;

            var result = hasher.VerifyHashedPassword(
                admin,
                admin.PasswordHash,
                password
            );

            if (result == PasswordVerificationResult.Failed)
                return null;

            var token = _jwtService.GenerateToken(admin.Username);

            return new AdminLoginResponse
            {
                Username = admin.Username,
                Token = token
            };
        }
    }
}
