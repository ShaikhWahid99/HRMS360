using System;

namespace HRMS.Models
{
    public class ExperienceDetail
    {
        public int ExperienceId { get; set; }
        public string DesignationName { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public int UserId { get; set; }
        public string CompanyName { get; set; }
    }
}