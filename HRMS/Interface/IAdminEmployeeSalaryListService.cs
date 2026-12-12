using HRMS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS.Interface
{
    internal interface IAdminEmployeeSalaryListService
    {
        List<EmployeeSalaryListItemModel> GetEmployeeSalaries(DateTime? startDate, DateTime? endDate, string search);
        string DeleteEmployeeSalary(int salaryId);
        string GeneratePayslipForUser(int userId, string month, int year, string payslipPath);
    }
}
