namespace eSchoolSystem.Areas.Admin.Models
{
    public class AttendanceStudentModel
    {
        public int EnrollmentId { get; set; }
        public int SectionId { get; set; }
        public int AttendanceStatusId { get; set; } // P, A, L
    }
}
