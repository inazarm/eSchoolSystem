using System;
using System.ComponentModel.DataAnnotations;

namespace eSchoolSystem.Data
{
    public class Attendance_d
    {
        [Key]
        public int AttendDetailId { get; set; }
        public int AttendanceId { get; set; }   // FK → Attendance_m
        public int EnrollmentId { get; set; }     // FK → Enrollment
        public int AttendanceStatusId { get; set; } // Present / Absent / Leave
        public bool IsActive { get; set; } = true;
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public DateTime? ModifiedOn { get; set; }
        public Attendance_m AttendanceMaster { get; set; }
        public Promotion Promotion { get; set; }
        public AttendanceStatus AttendanceStatus { get; set; }
    }

}
