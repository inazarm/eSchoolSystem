using System.Collections.Generic;

namespace eSchoolSystem.Areas.Admin.Models
{
    public class BulkResultEntryViewModel
    {
        public int ExamId { get; set; }
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public List<StudentBulkMarkEntry> Students { get; set; }
    }
}
