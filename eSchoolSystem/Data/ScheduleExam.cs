using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace eSchoolSystem.Data
{
    public class ScheduleExam
    {
        [Key]
        public int ScheduleExamId { get; set; }
        public int ExamId { get; set; }
        public int ClassId { get; set; }
        public ClassLevel ClassLevel { get; set; }
        public int AcademicYearId { get; set; }
        public AcademicYear AcademicYear { get; set; }
        public DateTime ExamStartDate { get; set; }
        public DateTime ExamEndDate { get; set; }
        public bool IsPublished { get; set; }
        public bool IsActive { get; set; }= true;
        public bool IsDeleted { get; set; } = false;
        public DateTime CreatedOn { get; set; }= DateTime.Now;
        public int CreatedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public int? ModifiedBy { get; set; }
        public Exam Exam { get; set; }
        public ICollection<ExamResult> ExamResults { get; set; }
    }
}
