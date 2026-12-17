using FinalProject.Core.Common;
using FinalProject.Core.Models;
using FinalProject.Core.Repository;
using FinalProject.Infra.Common;
using Oracle.ManagedDataAccess.Client;

namespace FinalProject.Infra.Repository
{
    public class LoginRepository : ILoginRepository
    {
        private readonly IDbContext dbContext;
        public LoginRepository(IDbContext _dbContext)
        {
            dbContext = _dbContext;
        }
        public Login Authentication(Login login)
        {
            return OracleParameters.Query<Login>(
                dbContext.Connection,
                "Login_Package.USER_LOGIN",
                parameters =>
                {
                    parameters.Add("USER_NAME", login.Username, OracleDbType.Varchar2);
                    parameters.Add("PASS", login.Password, OracleDbType.Varchar2);
                }).FirstOrDefault()!;
        }
    }
}
