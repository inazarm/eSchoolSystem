using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace eSchoolSystem.Areas.Admin.Models
{
    public class ResultPublishVM
    {
        public int? AcademicYearId { get; set; }
        public int? ExamId { get; set; }
        public int? ClassId { get; set; }
        public List<SelectListItem> AcademicYears { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> Exams { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> Classes { get; set; } = new List<SelectListItem>();
        public ResultPublishStatusVM Status { get; set; } = new ResultPublishStatusVM();
        public List<ResultPublishSummaryRowVM> SummaryRows { get; set; } = new List<ResultPublishSummaryRowVM>();
    }

    public class ResultPublishStatusVM
    {
        public int? ResultPublishId { get; set; }
        public bool HasResultData { get; set; }
        public bool IsPublished { get; set; }
        public bool IsLocked { get; set; }
        public string PublishedOnText { get; set; }
        public int TotalStudents { get; set; }
        public int TotalResultRows { get; set; }
        public string Message { get; set; }
    }

    public class ResultPublishSummaryRowVM
    {
        public int AcademicYearId { get; set; }
        public string AcademicYearName { get; set; }
        public int ExamId { get; set; }
        public string ExamName { get; set; }
        public int ClassId { get; set; }
        public string ClassName { get; set; }
        public int TotalStudents { get; set; }
        public int TotalResultRows { get; set; }
        public bool IsPublished { get; set; }
        public bool IsLocked { get; set; }
    }

    public class GradeSetupIndexVM
    {
        public List<GradeSetup> Grades { get; set; } = new List<GradeSetup>();
    }
}
