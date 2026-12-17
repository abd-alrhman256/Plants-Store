using FinalProject.Core.Models;
using FinalProject.Core.Repository;
using FinalProject.Core.Services;
using Oracle.ManagedDataAccess.Client;

namespace FinalProject.Infra.Services
{
    public class Role_Service : IRole_Service
    {
        private readonly IRole_Repository roleRepository;

        public Role_Service(IRole_Repository roleRepository)
        {
            this.roleRepository = roleRepository;
        }

        public List<Role> GET_ALL_ROLES()
        {
            return roleRepository.GET_ALL_ROLES();
        }

        public Role? GET_ROLE_BY_ID(int roleId)
        {
            return roleRepository.GET_ROLE_BY_ID(roleId);
        }

        public void CREATE_ROLE(Role role)
        {
            roleRepository.CREATE_ROLE(role);
        }

        public void UPDATE_ROLE(Role role)
        {
            roleRepository.UPDATE_ROLE(role);
        }

        public void DELETE_ROLE(int roleId)
        {
            try
            {
                roleRepository.DELETE_ROLE(roleId);
            }
            catch (OracleException exception) when (exception.Number == 20001)
            {
                throw new InvalidOperationException("Cannot delete a role that is still used by a login.");
            }
        }
    }
}
