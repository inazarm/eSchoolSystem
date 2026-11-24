using System;
using System.ComponentModel.DataAnnotations;

namespace eSchoolSystem.Data
{
    public class StudentAcademicHistory
    {
        [Key]
        public int HistoryId { get; set; }
        public int StudentId { get; set; }
        public Student Student { get; set; }
        public int ClassId { get; set; }
        public ClassLevel ClassLevel { get; set; }
        public int AcademicYearId { get; set; }
        public AcademicYear AcademicYear { get; set; }
        public decimal? TotalMarks { get; set; }
        public decimal? Percentage { get; set; }
        public string FinalGrade { get; set; }
        public bool IsPromoted { get; set; }
        public bool IsFailed { get; set; }

        public DateTime CreatedOn { get; set; } = DateTime.Now;
    }
}
