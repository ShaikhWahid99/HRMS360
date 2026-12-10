using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace HRMS.Models
{
    public class DeductionType
    {
        [Key]
        public int DeductionTypeId { get; set; } // Primary Key

        [Required]
        [StringLength(100)]
        public string DeductionsName { get; set; }

        // Navigation property
        public virtual ICollection<Deduction> Deductions { get; set; }
    }
}