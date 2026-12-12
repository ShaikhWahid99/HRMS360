using HRMS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS.Interface
{
    internal interface IAdminAllocateLeaveService
    {
        List<DepartmentDropdownModel> GetDepartments();
        List<LeaveTypeDropdownModel> GetLeaveTypes();
        string AllocateDepartmentLeave(AdminAllocateLeaveModel model);
    }
}
