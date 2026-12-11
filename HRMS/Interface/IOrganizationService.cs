using System.Collections.Generic;
using HRMS.Models;

namespace HRMS.Interface
{
    public interface IOrganizationService
    {
        List<Organization> GetAllOrganizations();
        Organization GetOrganizationById(int id);
        bool AddOrganization(Organization org);
        bool UpdateOrganization(Organization org);
        bool DeleteOrganization(int id);
    }
}