using FinalProject.Core.Models;
using FinalProject.Core.Repository;
using FinalProject.Core.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace FinalProject.Infra.Services
{
    public class LoginService : ILoginService
    {
        private readonly ILoginRepository loginRepository;
        private readonly IConfiguration configuration;

        public LoginService(ILoginRepository _loginRepository, IConfiguration _configuration)
        {
            loginRepository = _loginRepository;
            configuration = _configuration;
        }

        public string Authentication(Login login)
        {
            var result = loginRepository.Authentication(login);
            if (result == null)
            {
                return null!;
            }

            var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));
            var singinCredentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);
            var roleName = result.RoleId == 1 ? "Admin" : "Customer";
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, result.Username),
                new Claim(ClaimTypes.Role, roleName)
            };
            var tokenOptions = new JwtSecurityToken(
                issuer: configuration["Jwt:Issuer"],
                audience: configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(24),
                signingCredentials: singinCredentials
                );
            return new JwtSecurityTokenHandler().WriteToken(tokenOptions);
        }
    }
}

