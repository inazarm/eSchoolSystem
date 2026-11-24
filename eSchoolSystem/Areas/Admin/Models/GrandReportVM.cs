using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace eSchoolSystem.Areas.Admin.Models
{
    public class GrandReportVM
    {
        public int? AcademicYearId { get; set; }
        public int? ExamId { get; set; }
        public int? ClassId { get; set; }

        public string ReportTitle { get; set; }
        public string AcademicYearName { get; set; }
        public string ClassName { get; set; }
        public decimal GrandTotalMarks { get; set; }

        public List<SelectListItem> AcademicYears { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> Exams { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> Classes { get; set; } = new List<SelectListItem>();

        public List<GrandSubjectColumnVM> Subjects { get; set; } = new List<GrandSubjectColumnVM>();
        public List<GrandStudentRowVM> Students { get; set; } = new List<GrandStudentRowVM>();
    }

    public class GrandSubjectColumnVM
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public decimal TotalMarks { get; set; }
    }

    public class GrandStudentRowVM
    {
        public int StudentId { get; set; }
        public int RollNo { get; set; }
        public string StudentName { get; set; }
        public int? ClassId { get; set; }
        public string ClassName { get; set; }
        public decimal ObtainedMarks { get; set; }
        public decimal TotalMarks { get; set; }
        public decimal Percentage { get; set; }
        public int Rank { get; set; }
        public string DisplayRank { get; set; }
        public Dictionary<int, decimal?> SubjectMarks { get; set; } = new Dictionary<int, decimal?>();
    }

}
