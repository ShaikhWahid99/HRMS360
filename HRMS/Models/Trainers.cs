using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace HRMS.Models
{
    public class Trainers
    {
        public int TrainerId { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Role { get; set; }

        public string Email { get; set; }

        public string Description { get; set; }

        public string Status { get; set; }

        public long Phone { get; set; }

        public string ProfilePicture { get; set; }
    }
}