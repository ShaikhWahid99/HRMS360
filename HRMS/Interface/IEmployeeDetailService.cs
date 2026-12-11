using System.Collections.Generic;
using HRMS.Models;

namespace HRMS.Interface
{
    public interface IEmployeeDetailService
    {
        // Bank (newest first)
        List<BankDetail> GetBankList(int userId);
        void AddBank(BankDetail bank);
        void UpdateBank(BankDetail bank);

        // Family (newest first)
        List<FamilyDetail> GetFamily(int userId);
        void AddFamily(FamilyDetail family);
        void UpdateFamily(FamilyDetail family);

        // Education (newest first)
        List<EducationDetail> GetEducation(int userId);
        void AddEducation(EducationDetail education);
        void UpdateEducation(EducationDetail education);

        // Experience (newest first)
        List<ExperienceDetail> GetExperience(int userId);
        void AddExperience(ExperienceDetail experience);
        void UpdateExperience(ExperienceDetail experience);
    }
}