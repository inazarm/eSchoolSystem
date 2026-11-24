using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace eSchoolSystem.Areas.Admin.Models
{
    public class TeacherModel
    {
        public int iTeacherId { get; set; }

        [Required(ErrorMessage = "Please enter first name")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Please enter last name")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Please enter Qualification")]
        public string Qualification { get; set; }

        [Required(ErrorMessage = "Please enter contact number")]
        public string Contact { get; set; }

        [Required(ErrorMessage = "Please enter email address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Please enter CNIC number")]
        public string CNIC { get; set; }

        [Required(ErrorMessage = "Please Select Date of Birth")]
        public DateTime DOB { get; set; }

        [Required(ErrorMessage = "Please choose gender")]
        public string Gender { get; set; }

        [Required(ErrorMessage = "Please enter Subject name")]
        public string Subject { get; set; }

        [Required(ErrorMessage = "Please enter joining date")]
        public DateTime JoiningDate { get; set; }

        [Required(ErrorMessage = "Please enter salary amount")]
        public decimal Salary { get; set; }
        public string ProfileImgURL { get; set; }
        public IFormFile ProfileImage { get; set; }
    }
}
