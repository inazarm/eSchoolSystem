using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace eSchoolSystem.Data
{
    public class AppRole
    {
        [Key]
        public int Id { get; set; }
        public string RoleName { get; set; }
        public string RoleDescription { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }=DateTime.Now;
        public int? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public ICollection<RolePermission> RolePermissions { get; set; }
    }
}
