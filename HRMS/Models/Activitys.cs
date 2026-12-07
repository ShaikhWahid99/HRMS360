using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HRMS.Models
{
    public class Activitys
    {

      
        public int ActivityId { get; set; }

      
        public string Title { get; set; }

        public string ActivityType { get; set; }

       
        public DateTime DueDate { get; set; }

        public string Owner { get; set; }

      
        public DateTime CreatedDate { get; set; }

        public string Description { get; set; }

      
        public string Status { get; set; }
    }
}