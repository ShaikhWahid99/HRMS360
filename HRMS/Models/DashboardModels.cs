namespace HRMS.Models
{
    // One row for the Employees card and the Birthdays card
    public class DashEmployee
    {
        public string Name { get; set; }
        public string Designation { get; set; }
        public string Department { get; set; }
        public string ProfilePicture { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
    }

    // One row per department (for the department chart later)
    public class DeptCount
    {
        public string DepartmentName { get; set; }
        public int Count { get; set; }
    }


    // All the small numbers for the dashboard cards
    public class DashCounts
    {
        public int PresentToday { get; set; }
        public int TotalAttendance { get; set; }
        public int LateToday { get; set; }
        public int AbsentToday { get; set; }
        public int TotalProjects { get; set; }
        public int TotalTasks { get; set; }
        public int CompletedTasks { get; set; }
        public int OngoingTasks { get; set; }
        public int OnHoldTasks { get; set; }
        public int PendingTasks { get; set; }
        public int PendingLeaves { get; set; }
        public int PayslipsThisMonth { get; set; }
        public int AdminCount { get; set; }
        public int ManagerCount { get; set; }
        public int EmployeeCount { get; set; }
    }

    // One row of the Projects card
    public class DashProject
    {
        public string Code { get; set; }
        public string ProjectName { get; set; }
        public string Leader { get; set; }
        public int CompletedTasks { get; set; }
        public int TotalTasks { get; set; }
        public int Percent { get; set; }
        public string Deadline { get; set; }
        public string Priority { get; set; }
    }


    public class TopPerformer
    {
        public string Name { get; set; }
        public string Designation { get; set; }
        public int Percent { get; set; }
    }

    // One row of the Tasks card
    public class DashTask
    {
        public string Title { get; set; }
        public string Status { get; set; }
        public string Deadline { get; set; }

        // CSS class for the coloured status badge
        public string BadgeClass
        {
            get
            {
                if (Status == "Onhold") return "bg-soft-pink";
                if (Status == "Inprogress") return "bg-transparent-purple";
                if (Status == "Completed") return "badge-success-transparent";
                return "badge-secondary-transparent";
            }
        }


    }

    // One option of the Leave Type dropdown
    public class LeaveTypeItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}

