using System;

namespace eSchoolSystem.Areas.Admin.Models
{
    public class ExamScheduleListViewModel
    {
        public int ScheduleExamId { get; set; }
        public int ExamId { get; set; }
        public string ExamName { get; set; }
        public string ClassName { get; set; }
        public string AcademicYear { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsPublished { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
    }
}
