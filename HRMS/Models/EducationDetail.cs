using System;

namespace HRMS.Models
{
    public class EducationDetail
    {
        public int EducationDetailsId { get; set; }
        public string EducationType { get; set; }
        public string UniversityName { get; set; }
        public int UserId { get; set; }
        public DateTime? startdate { get; set; }
        public DateTime? enddate { get; set; }
    }
}