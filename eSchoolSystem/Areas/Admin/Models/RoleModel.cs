using System.ComponentModel.DataAnnotations;

namespace eSchoolSystem.Areas.Admin.Models
{
    public class RoleModel
    {
        public int Id { get; set; }

        [Required]
        public string RoleName { get; set; }

        public string RoleDescription { get; set; }

        public bool IsActive { get; set; }
    }
}
