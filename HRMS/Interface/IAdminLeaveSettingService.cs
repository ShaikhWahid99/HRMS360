using HRMS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS.Interface
{
    internal interface IAdminLeaveSettingService
    {
        List<AdminLeaveSettingModel> GetLeaveSettings();
        string ToggleLeaveTypeStatus(int leaveTypeId);
        string UpdateLeaveType(int leaveTypeId, string leaveType, string status);
        List<LeaveSettingDepartmentModel> GetDepartments();
        string SaveCustomPolicy(int departmentId, int leaveTypeId, int leavesCount);
    }
}
