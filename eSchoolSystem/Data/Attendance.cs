using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace eSchoolSystem.Data
{
    public class Attendance
    {
        [Key]
        public int Id { get; set; }
        public int SessionId { get; set; }
        public int StdId { get; set; }
        public int EnrolId { get; set; }
        public DateTime AttendanceDate { get; set; }
        [Required]
        [Column(TypeName = "char(1)")]
        public string AttendaceStatus { get; set; } //P/A/L
        public bool IsPresent { get; set; }
        public bool Status { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime UpdatedOn { get; set; }
        public AttendanceSession AttendanceSession { get; set; }
    }
}
