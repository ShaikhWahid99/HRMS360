using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace HRMS.Models
{
    public class MasterIndicators
    {
        [Key]
        public int MasterIndicatorId { get; set; }
        public string MasterIndicatorType { get; set; }
        public string MasterIndicatorName { get; set; }
        public string Status { get; set; }
    }
}