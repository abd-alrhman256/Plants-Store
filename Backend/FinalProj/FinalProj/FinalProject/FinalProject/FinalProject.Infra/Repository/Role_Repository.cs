using FinalProject.Core.Common;
using FinalProject.Core.Models;
using FinalProject.Core.Repository;
using FinalProject.Infra.Common;
using Oracle.ManagedDataAccess.Client;

namespace FinalProject.Infra.Repository
{
    public class Role_Repository : IRole_Repository
    {
        private readonly IDbContext dbContext;

        public Role_Repository(IDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public List<Role> GET_ALL_ROLES()
        {
            return OracleParameters.Query<Role>(
                dbContext.Connection,
                "ROLE_PACKAGE.GET_ALL_ROLES");
        }

        public Role? GET_ROLE_BY_ID(int roleId)
        {
            return OracleParameters.Query<Role>(
                dbContext.Connection,
                "ROLE_PACKAGE.GET_ROLE_BY_ID",
                parameters => parameters.Add("P_ROLE_ID", roleId, OracleDbType.Decimal))
                .FirstOrDefault();
        }

        public void CREATE_ROLE(Role role)
        {
            OracleParameters.Execute(
                dbContext.Connection,
                "ROLE_PACKAGE.CREATE_ROLE",
                parameters => parameters.Add("P_ROLE_NAME", role.RoleName, OracleDbType.Varchar2));
        }

        public void UPDATE_ROLE(Role role)
        {
            OracleParameters.Execute(
                dbContext.Connection,
                "ROLE_PACKAGE.UPDATE_ROLE",
                parameters =>
                {
                    parameters.Add("P_ROLE_ID", role.RoleId, OracleDbType.Decimal);
                    parameters.Add("P_ROLE_NAME", role.RoleName, OracleDbType.Varchar2);
                });
        }

        public void DELETE_ROLE(int roleId)
        {
            OracleParameters.Execute(
                dbContext.Connection,
                "ROLE_PACKAGE.DELETE_ROLE",
                parameters => parameters.Add("P_ROLE_ID", roleId, OracleDbType.Decimal));
        }
    }
}
