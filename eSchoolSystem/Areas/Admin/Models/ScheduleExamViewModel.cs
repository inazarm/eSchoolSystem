using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace eSchoolSystem.Areas.Admin.Models
{
    public class ScheduleExamViewModel
    {
        public int ScheduleExamId { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Select an exam.")]
        public int ExamId { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Select a class.")]
        public int ClassId { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Select an academic year.")]
        public int AcademicYearId { get; set; }
        [Required]
        public DateTime ExamStartDate { get; set; }
        [Required]
        public DateTime ExamEndDate { get; set; }
        public bool IsPublished { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }
        public List<SelectListItem> Exams { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> Classes { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> AcademicYears { get; set; } = new List<SelectListItem>();
    }
}
