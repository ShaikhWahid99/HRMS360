using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


namespace HRMS.Models
{
    public class FileUploadModel
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public string FileName { get; set; }

        public string FilePath { get; set; }
    }
}
