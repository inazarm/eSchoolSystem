using System;
using System.ComponentModel.DataAnnotations;

namespace eSchoolSystem.Data
{
    public class AcademicYear
    {
        [Key]
        public int AcademicYearId { get; set; }
        [Required]
        [StringLength(20)]
        public string YearName { get; set; } // 2025-2026
        public int ShortName { get; set; } // 2526
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public int CreateBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public int? ModifiedBy { get; set; }
    }
}
