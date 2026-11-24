using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace eSchoolSystem.Data
{
    public class AppMenu
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }          // Students
        public string Controller { get; set; }    // Student
        public string Action { get; set; }        // Index
        public string Area { get; set; }          // Admin
        public string Icon { get; set; }          // fa-user
        public int? ParentId { get; set; }        // For sub menu
        public int DisplayOrder { get; set; }

        public bool IsActive { get; set; } = true;
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public int? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public virtual AppMenu Parent { get; set; }
        public virtual ICollection<AppMenu> Children { get; set; }
    }
}
