using System;
using System.Collections.Generic;

namespace HRMS.Models
{
    public class TaskBoards
    {
        public int TaskBoardId { get; set; }
        public int ProjectId { get; set; }
        public string ProjectName { get; set; }
        public int TaskId { get; set; }
        public string Title { get; set; }
        public string Status { get; set; }
        public string Priority { get; set; }
        public int Percentage { get; set; }
        public DateTime DueDate { get; set; }

        public List<TaskBoardMember> Members { get; set; }
    }

    public class TaskBoardMember
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string ProfilePicture { get; set; }
    }
}