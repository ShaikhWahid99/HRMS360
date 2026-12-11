using System;

namespace HRMS.Models
{
    public class FamilyDetail
    {
        public int FamilyDetailId { get; set; }
        public string Name { get; set; }
        public string Relation { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string phone { get; set; }
        public int UserId { get; set; }
    }
}