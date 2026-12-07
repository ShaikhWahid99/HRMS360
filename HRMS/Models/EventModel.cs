using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HRMS.Models
{
    public class EventModel
    {
      
        public int Id { get; set; }
       
        public string Title { get; set; }
      
        public string Date { get; set; }
        public int EventTypeId { get; set; }

        public string Status { get; set; }
    }
}