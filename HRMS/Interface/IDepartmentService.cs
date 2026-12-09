using System.Collections.Generic;
using HRMS.Models;

namespace HRMS.Interface
{
    public interface IDepartmentService
    {
        List<Department> GetDepartments(string status, string sortBy);
        bool DepartmentExists(string name, int excludeId);
        int AddDepartment(Department department);
        int UpdateDepartment(Department department);
        int DeleteDepartment(int departmentId);
    }
}