using FinalProject.Core.Models;

namespace FinalProject.Core.Repository
{
    public interface IRole_Repository
    {
        List<Role> GET_ALL_ROLES();

        Role? GET_ROLE_BY_ID(int roleId);

        void CREATE_ROLE(Role role);

        void UPDATE_ROLE(Role role);

        void DELETE_ROLE(int roleId);
    }
}
