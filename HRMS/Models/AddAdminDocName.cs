using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace HRMS.Models
{
    public class AddAdminDocName
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "DocName is required.")]

        public string DocName { get; set; }
    }
}