using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace HRMS.Models
{
    public class TrainingType
    {
        public int TrainingTypeId { get; set; }

        public string TrainingTypeName { get; set; }

        
        public string Description { get; set; }

       
        public string Status { get; set; }
    }
}