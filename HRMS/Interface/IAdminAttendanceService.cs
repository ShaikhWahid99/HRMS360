using HRMS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS.Interface
{
    internal interface IAdminAttendanceService
    {

        AdminAttendanceDashboardModel GetTodayDashboard();
        List<AttendanceDepartmentModel> GetDepartments();
        List<AdminAttendanceModel> GetAdminAttendanceList();
        string UpdateAttendance(AdminAttendanceModel model);
    }
}
