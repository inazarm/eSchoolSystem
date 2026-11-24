using System.ComponentModel.DataAnnotations;

namespace eSchoolSystem.Areas.Admin.Models
{
    public class SubjectMarkEntry
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public decimal TotalMarks { get; set; } = 100;
        public decimal? MarksObtained { get; set; }
        public bool IsAbsent { get; set; }
        public decimal? Percentage { get; set; }
        public string Grade { get; set; }
    }
}
