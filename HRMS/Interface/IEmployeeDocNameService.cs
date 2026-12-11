using System;
using System.Data;
using HRMS.Models;

namespace HRMS.Interface
{
    public interface IEmployeeDocNameService
    {
        int InsertEmployeeDocName(EmployeeDocName doc);
        DataTable GetEmployeeDocNames();
        DataTable GetEmployeeDocNameById(int id);
        int UpdateEmployeeDocName(EmployeeDocName doc);
        int DeleteEmployeeDocName(int id);
    }
}