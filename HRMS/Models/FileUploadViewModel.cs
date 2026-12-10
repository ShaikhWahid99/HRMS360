using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace HRMS.Models
{
    public class FileUploadViewModel
    {
        public int UserId { get; set; }
        public List<string> DocumentTypes { get; set; } = new List<string>();
        //public List<IFormFile> Files { get; set; } = new List<IFormFile>();

        [ForeignKey("AddAdminDocName")]
        public int Id { get; set; }
        public AddAdminDocName AddEmployeeDocName { get; set; }
    }
}