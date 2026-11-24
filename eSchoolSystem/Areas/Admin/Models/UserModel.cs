using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace eSchoolSystem.Areas.Admin.Models
{
    public class UserModel
    {
        public int iUserId { get; set; }
        public int tRoleId { get; set; }
        public string FullName { get; set; }
        [RegularExpression("^[^\\s]+$", ErrorMessage = "No spaces are allowed in the username.")]
        [StringLength(20, MinimumLength = 4, ErrorMessage = "Username must be between 4 and 20 characters.")]        public string UserName { get; set; }
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 6)]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Required]
        [RegularExpression(@"^\d+$", ErrorMessage = "Only numbers allowed.")]
        public string ContactNo { get; set; }
        public bool isActive { get; set; }
        public bool tUserStatus { get; set; }
        public string Remarks { get; set; }
        [Required]
        public int RoleId { get; set; }
        public List<SelectListItem> Roles { get; set; }
        public string RoleName { get; set; }
        public string CreatedByName { get; set; }
        public string ModifiedName { get; set; }
        public DateTime CreatedOn { get; set; }
        public string ShortCreatedDate => CreatedOn.ToShortDateString();
        public int CreatedBy { get; set; }
        public DateTime ModifiedDate { get; set; }
        public string ShortModifiedDate => ModifiedDate.ToShortDateString();
        public int ModifiedBy { get; set; }

    }
}
