using System.Collections.Generic;
using HRMS.Models;

namespace HRMS.Interface
{
    public interface IDesignationService
    {
        List<Designation> GetDesignations();

        List<Department> GetDepartments();

        void AddDesignation(Designation designation);

        void UpdateDesignation(Designation designation);

        void DeleteDesignation(int id);
    }
}
