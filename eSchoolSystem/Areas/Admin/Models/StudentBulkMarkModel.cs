namespace eSchoolSystem.Areas.Admin.Models
{
    public class StudentBulkMarkModel
    {
        public int CourseId { get; set; }

        public decimal TotalMarks { get; set; } = 100;

        public decimal? MarksObtained { get; set; }

        public bool IsAbsent { get; set; }
    }
}
