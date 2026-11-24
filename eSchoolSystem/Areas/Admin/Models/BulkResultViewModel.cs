using System.Collections.Generic;

namespace eSchoolSystem.Areas.Admin.Models
{
    public class BulkResultViewModel
    {
        public int AcademicYearId { get; set; }
        public int ClassId { get; set; }
        public int ExamId { get; set; }
        public List<BulkStudentModel> Students { get; set; } = new List<BulkStudentModel>();
        public List<SubjectMarkEntry> Subjects { get; set; } = new List<SubjectMarkEntry>();
    }
}
