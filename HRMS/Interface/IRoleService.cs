using System.Collections.Generic;
using HRMS.Models;

namespace HRMS.Interface
{
    public interface IRoleService
    {
        List<Role> GetRoles(string status, string sortBy);

        void AddRole(Role role);

        void UpdateRole(Role role);

        void DeleteRole(int id);
    }
}
