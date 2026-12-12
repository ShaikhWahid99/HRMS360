using HRMS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS.Interface
{
    internal interface IAdminTransactionHistoryService
    {
        List<PayslipTransactionItemModel> GetPayslipTransactions(string month, int? year, string department, string designation);
        List<string> GetDistinctDepartments();
        List<string> GetDistinctDesignations();
        string DeletePayslipTransaction(int payslipId);
    }
}
