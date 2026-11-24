using System;
using System.ComponentModel.DataAnnotations;


namespace eSchoolSystem.Data
{
    public class User
    {
        [Key]
        public int iUserId { get; set; }

        public int tRoleId { get; set; }

        public string FullName { get; set; }
        public string UserName { get; set; }

       

        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
       
        [DataType(DataType.Password)]
        public string Password { get; set; }

        public string ContactNo { get; set; }
       
        public bool isActive { get; set; }
        public bool tUserStatus { get; set; }
        public string Remarks { get; set; }

        public DateTime CreatedOn { get; set; }
        public int CreatedBy { get; set; }

        public DateTime ModifiedDate { get; set; }
        public int ModifiedBy { get; set; }

    }
}
