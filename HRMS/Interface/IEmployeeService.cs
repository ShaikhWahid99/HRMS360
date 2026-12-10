using System;
using System.Collections.Generic;
using HRMS.Models;

namespace HRMS.Interface
{
    public interface IEmployeeService
    {
        List<User> GetEmployees(
            DateTime? startDate,
            DateTime? endDate,
            int designationId,
            string status,
            string sortBy
        );

        List<Role> GetRoles();

        List<Department> GetDepartments();

        List<Designation> GetDesignations();

        List<User> GetManagers();

        bool EmailExists(string email, int excludeUserId);

        void AddEmployee(User employee);

        void UpdateEmployee(User employee);

        void DeleteEmployee(int userId);

        int GetTotalEmployeeCount();

        int GetActiveEmployeeCount();

        int GetInactiveEmployeeCount();

        int GetNewJoinerCount();
    }
}
