
using System;
using System.Collections.Generic;

namespace HRMS.Models
{
    public class Projects
    {
        public int ProjectID { get; set; }
        public string ProjectName { get; set; }
        public string Description { get; set; }
        public string Leader { get; set; }
        public string Team { get; set; }
        public DateTime? Deadline { get; set; }
        public string Priority { get; set; }
        public string Status { get; set; }
        public int CompletedTasks { get; set; }
        public int TotalTasks { get; set; }

        public List<ProjectTeamMember> TeamMembers { get; set; }
    }
}
