using System.Collections.Generic;
using HRMS.Models;

namespace HRMS.Interface
{
    public interface IAdminDashService
    {
        int GetTotalEmployees();
        List<DashEmployee> GetRecentEmployees();
        List<DashEmployee> GetBirthdays(int daysAhead);   // 0 = today, 1 = tomorrow
        List<DeptCount> GetEmployeesByDepartment();
        DashCounts GetCounts();
        List<DashProject> GetProjects();
        TopPerformer GetTopPerformer();
    }
}