using System;
using System.ComponentModel.DataAnnotations;

namespace eSchoolSystem.Data
{
    public class ExamResult
    {
        [Key]
        public int ExamResultId { get; set; }
        public int PromotionId { get; set; }
        public Promotion Promotion { get; set; }
        public int ExamId { get; set; }
        public Exam Exam { get; set; }
        public int CourseId { get; set; }   // Subject
        public Course Course { get; set; }
        public int StudentId { get; set; }
        public Student Student { get; set; }
        [Required]
        public decimal? MarksObtained { get; set; }
        public decimal TotalMarks { get; set; }
        public decimal? Percentage { get; set; }
        public string Grade { get; set; }
        public bool IsPassed { get; set; }
        public string Remarks { get; set; }
        public bool IsAbsent { get; set; } = false;
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public int CreatedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public int? ModifiedBy { get; set; }
    }
}
