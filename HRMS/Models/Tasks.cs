
using System;
using System.ComponentModel.DataAnnotations;

namespace HRMS.Models
{
    public class Tasks
    {
        public int TaskId { get; set; }

        [Required]
        public int ProjectId { get; set; }

        [Required]
        [StringLength(255)]
        public string Title { get; set; }

        [StringLength(1000)]
        public string Description { get; set; }

        [Required]
        [StringLength(50)]
        public string Status { get; set; }

        [Required]
        [StringLength(50)]
        public string Priority { get; set; }

        [StringLength(255)]
        public string FilePath { get; set; }

        [Required]
        public DateTime Deadline { get; set; }
    }
}
