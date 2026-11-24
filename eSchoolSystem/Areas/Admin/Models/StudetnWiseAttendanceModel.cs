using System;

namespace eSchoolSystem.Areas.Admin.Models
{
    public class StudetnWiseAttendanceModel
    {
        public int ClassId { get; set; }
        public int EnrollmentId { get; set; }
        public int StatusId { get; set; }
        public DateTime AttendanceDate { get; set; }
    }
}
