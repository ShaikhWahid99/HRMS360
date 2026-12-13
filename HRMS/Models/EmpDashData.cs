namespace HRMS.Models
{
    // All the numbers and text for one employee's dashboard
    public class EmpDashData
    {
        public int UserId { get; set; }

        // Profile
        public string FullName { get; set; }
        public string Designation { get; set; }
        public string Department { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Manager { get; set; }
        public string Joined { get; set; }
        public string ProfilePicture { get; set; }

        // Latest leave request
        public string LatestLeaveDate { get; set; }
        public string LatestLeaveStatus { get; set; }

        // This year
        public int OnTimeDays { get; set; }
        public int LateDays { get; set; }
        public int AbsentDays { get; set; }
        public int WorkedDays { get; set; }
        public int LeavesTaken { get; set; }
        public int PendingLeaves { get; set; }

        // Hours
        public decimal TodayHours { get; set; }
        public decimal WeekHours { get; set; }
        public decimal MonthHours { get; set; }
        public decimal OvertimeMonth { get; set; }
        public decimal TodayProduction { get; set; }
        public decimal TodayBreak { get; set; }
        public decimal TodayOvertime { get; set; }
        public string PunchIn { get; set; }

        public int TotalLeaves { get; set; }
        public int PerformancePct { get; set; }
        public int PunchState { get; set; }   // 0 = not in, 1 = punched in, 2 = done

    }
}