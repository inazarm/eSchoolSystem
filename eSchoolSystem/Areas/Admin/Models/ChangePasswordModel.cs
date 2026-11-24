using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace eSchoolSystem.Areas.Admin.Models
{
    public class ChangePasswordModel
    {
        public int? UserId { get; set; }
        public string UserName { get; set; }
        public string FullName { get; set; }

        public string CurrentPassword { get; set; }

        public string NewPassword { get; set; }

        public string ConfirmPassword { get; set; }

        public int RoleId { get; set; }

        public List<SelectListItem> Users { get; set; } = new List<SelectListItem>();
    }
}
