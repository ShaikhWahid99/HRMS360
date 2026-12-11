using System.Collections.Generic;
using HRMS.Models;

namespace HRMS.Interface
{
    public interface IUserService
    {
        User GetUserById(int id);
        int GetUserIdByEmail(string email);
        bool EmailExists(string email, int excludeId);
        void UpdateUser(User user);


        // for the dropdowns in the edit modal
        List<Department> GetDepartmentList();
        List<Designation> GetDesignationList();
    }
}