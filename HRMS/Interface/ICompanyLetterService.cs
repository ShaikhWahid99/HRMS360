using System.Collections.Generic;
using HRMS.Models;

namespace HRMS.Interface
{
    public interface ICompanyLetterService
    {
        // All letters of the employee with this email (optional search)
        List<CompanyLetterModel> GetLettersByEmail(string email, string search);

        // One letter, only if it belongs to this email. Returns null if not found.
        CompanyLetterModel GetLetterByIdAndEmail(int documentId, string email);
    }
}
