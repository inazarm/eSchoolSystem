using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace eSchoolSystem.Data
{
    public class Exam
    {
        [Key]
        public int ExamId { get; set; }
        public string ExamName { get; set; }// Mid Term / Final / Unit Test 1
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; } = false;
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public int CreatedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public int? ModifiedBy { get; set; }
        public ICollection<ScheduleExam> ScheduleExams { get; set; }

        //[Key]
        //public int ExamId { get; set; }
        //[Required]
        //public string ExamName { get; set; }   // Mid Term / Final / Unit Test 1
        //public int ClassId { get; set; }
        //public ClassLevel ClassLevel { get; set; }
        //public int AcademicYearId { get; set; }
        //public AcademicYear AcademicYear { get; set; }
        //public DateTime ExamStartDate { get; set; }
        //public DateTime ExamEndDate { get; set; }
        //public bool IsPublished { get; set; } = false;

        //// Navigation
        //public ICollection<ExamResult> ExamResults { get; set; }
    }
}
