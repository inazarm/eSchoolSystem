using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace eSchoolSystem.Data
{
    public class Attendance_m
    {
        [Key]
        public int AttendanceId { get; set; }
        public int ClassId { get; set; }
        public int SectionId { get; set; }
        public int? SubjectId { get; set; } // NULL = Daily attendance
        public DateTime AttendDate { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public int CreatedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public int? ModifiedBy { get; set; }
        public ICollection<Attendance_d> Details { get; set; }
    }

}
