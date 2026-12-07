using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace HRMS.Models
{
    public class AdminDocuments
    {
        [Key]
        public int AdminDocId { get; set; }
        public string Email { get; set; }
        public string DocName { get; set; }
        public string DocFile { get; set; }
    }
}