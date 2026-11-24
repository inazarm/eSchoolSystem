using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace eSchoolSystem.Areas.Admin.Models
{
    public class StudentResultEntryViewModel
    {
        public int AcademicYearId { get; set; }
        public int ExamId { get; set; }
        public int StudentId { get; set; }
        public int ClassId { get; set; }
        public string StudentName { get; set; }
        public List<SubjectMarkEntry> Subjects { get; set; }
        public List<SelectListItem> AcademicYear { get; set; }
        public List<SelectListItem> Exams { get; set; }
        public List<SelectListItem> Classes { get; set; }
        public List<SelectListItem> Students { get; set; }
    }
}
