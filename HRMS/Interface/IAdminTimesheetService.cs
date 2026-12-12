using HRMS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS.Interface
{
    internal interface IAdminTimesheetService
    {
        List<AdminTimesheetProjectModel> GetProjects();
        List<AdminTimesheetModel> GetAdminTimesheetList();
        string ApproveSelectedTimesheets(string timesheetIds, string approvedBy);
        string RejectSelectedTimesheets(string timesheetIds, string rejectedBy);
    }
}
