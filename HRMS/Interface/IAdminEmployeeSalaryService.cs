using HRMS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS.Interface
{
    internal interface IAdminEmployeeSalaryService
    {
        List<PayrollEmployeeDropdownModel> GetEmployees();
        List<SalaryEarningItemModel> GetMasterEarningsPreview();
        List<SalaryDeductionItemModel> GetMasterDeductionsPreview();
        EmployeeSalaryCalculationResultModel GetEmployeeSalaryBreakdown(int userId, decimal totalSalary);
        string AddEmployeeSalary(int userId, decimal totalSalary);
    }
}
