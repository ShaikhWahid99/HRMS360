using System;
using System.Collections.Generic;
using HRMS.Models;

namespace HRMS.Interface
{
    public interface IEmpDashService
    {
        EmpDashData GetDashboard(string email);
        List<DashProject> GetMyProjects(int userId);
        List<DashTask> GetMyTasks(int userId);
        List<DashEmployee> GetTeamMembers(int userId);
        List<DashEmployee> GetTeamBirthdays(int userId);
        List<LeaveTypeItem> GetLeaveTypes();
        int GetRemainingLeaves(int userId, int leaveTypeId);
        void AddLeave(int userId, int leaveTypeId, DateTime fromDate, DateTime toDate, int days, string reason);
        void PunchIn(int userId);
        void PunchOut(int userId);

        void LunchIn(int userId);
        void LunchOut(int userId);
    }
}