using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace eSchoolSystem.Data
{
    public class AttendanceSession
    {
        [Key]
        public int SessionId { get; set; }
        [Required]
        public int EnrolId { get; set; }
        [Required]
        public DateTime AttendanceDate { get; set; }
        public bool IsFinalized { get; set; } = false;
        public int? CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }

        // Navigation (optional but recommended)
        public ICollection<Attendance> Attendances { get; set; }

    }
}
