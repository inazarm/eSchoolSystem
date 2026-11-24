using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace eSchoolSystem.Data
{
    public class Teacher
    {
        [Key]
        public int iTeacherId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
        public string Contact { get; set; }
        public string Email { get; set; }
        public string CNIC { get; set; }
        public DateTime DOB { get; set; }
        public string Gender { get; set; }
        public string Qualification { get; set; }
        public string Subject { get; set; }
        public DateTime JoiningDate { get; set; }
        public decimal Salary { get; set; }
        public string ProfilePicture { get; set; }

        public bool Status { get; set; }
        public bool isDeleted { get; set; }
        public Teacher()
        {
            FullName = FirstName + " " + LastName;
        }

        public DateTime CreatedOn { get; set; }
        public DateTime ModifiedOn { get; set; }
        public int CreatedBy { get; set; }
        public int ModifiedBy { get; set; }
    }
}
