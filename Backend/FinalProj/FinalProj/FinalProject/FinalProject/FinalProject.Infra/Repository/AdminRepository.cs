using Dapper;
using FinalProject.Core.Common;
using FinalProject.Core.Models;
using FinalProject.Core.Repository;
using FinalProject.Infra.Common;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject.Infra.Repository
{
    public class AdminRepository : IAdminRepository
    {
        private readonly IDbContext dbContext;

        public AdminRepository(IDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        public List<Admin> GetAllAdmin()
        {
            return OracleParameters.Query<Admin>(dbContext.Connection, "ADMINS_PACKAGE.GetAllAdmins");
        }

        public void CreateAdmin(Admin admin)
        {
            var paramert = new DynamicParameters();
            paramert.Add("pusername", admin.Username, dbType: DbType.String, direction: ParameterDirection.Input);
            paramert.Add("ppassword_hash", admin.PasswordHash, dbType: DbType.String, direction: ParameterDirection.Input);
            paramert.Add("pfull_name", admin.FullName, dbType: DbType.String, direction: ParameterDirection.Input);
            paramert.Add("pemail", admin.Email, dbType: DbType.String, direction: ParameterDirection.Input);

            dbContext.Connection.Execute("ADMINS_PACKAGE.CreatAdmins", paramert, commandType: CommandType.StoredProcedure);

        }

        public void UpdateAdmin(Admin admin)
        {
            var paramert = new DynamicParameters();
            paramert.Add("ID", admin.AdminId, dbType: DbType.Int32, direction: ParameterDirection.Input);
            paramert.Add("pusername", admin.Username, dbType: DbType.String, direction: ParameterDirection.Input);

            paramert.Add("pfull_name", admin.FullName, dbType: DbType.String, direction: ParameterDirection.Input);
            paramert.Add("pemail", admin.Email, dbType: DbType.String, direction: ParameterDirection.Input);

            dbContext.Connection.Execute("ADMINS_PACKAGE.UpdatAdmins", paramert, commandType: CommandType.StoredProcedure);

        }
        public void UpdatAdminPassword(Admin admin)
        {
            var paramert = new DynamicParameters();
            paramert.Add("ID", admin.AdminId, dbType: DbType.Int32, direction: ParameterDirection.Input);
            paramert.Add("ppassword_hash", admin.PasswordHash, dbType: DbType.String, direction: ParameterDirection.Input);
            dbContext.Connection.Execute("ADMINS_PACKAGE.UpdatAdminPassword", paramert, commandType: CommandType.StoredProcedure);
        }

        public void DeleteAdmin(int id)
        {
            var paramert = new DynamicParameters();
            paramert.Add("ID", id, dbType: DbType.Int32, direction: ParameterDirection.Input);
            dbContext.Connection.Execute("ADMINS_PACKAGE.Deletadmins", paramert, commandType: CommandType.StoredProcedure);
        }
        public Admin GetAdminbyID(int id)
        {
            return OracleParameters.Query<Admin>(
                dbContext.Connection,
                "ADMINS_PACKAGE.GetadminsByID",
                parameters => parameters.Add("ID", id, OracleDbType.Decimal)).FirstOrDefault()!;
        }

        public Admin GetAdminByUsername(string username)
        {
            return OracleParameters.Query<Admin>(
                dbContext.Connection,
                "ADMINS_PACKAGE.GetAdminByUsername",
                parameters => parameters.Add("pUSERNAME", username, OracleDbType.Varchar2)).FirstOrDefault()!;
        }
    }
}