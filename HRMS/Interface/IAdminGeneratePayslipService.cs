using HRMS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS.Interface
{
    internal interface IAdminGeneratePayslipService
    {
        List<PayslipEmployeeOptionModel> GetEmployeesForPayslip();
        string GeneratePayslips(int? userId, string month, int year);
    }
}
