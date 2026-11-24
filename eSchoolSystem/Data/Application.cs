using System;
using System.ComponentModel.DataAnnotations;

namespace eSchoolSystem.Data
{
    public class Application
    {
        [Key]
        public int AppID { get; set; }
        [StringLength(100)]
        public string ShortName { get; set; }

        public string FullName { get; set; }
        public string TagName { get; set; }

        public int CreatedBy { get; set; }

        public int? ModifiedBy { get; set; }

        public DateTime CreatedOn { get; set; } = DateTime.Now;

        public DateTime? ModifiedOn { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
