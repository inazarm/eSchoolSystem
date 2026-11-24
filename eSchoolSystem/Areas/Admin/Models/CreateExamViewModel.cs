using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace eSchoolSystem.Areas.Admin.Models
{
    public class CreateExamViewModel
    {
        public int ExamId { get; set; }
        [Required]
        public string ExamName { get; set; }
        [Required]
        public int ClassId { get; set; }
        [Required]
        public int AcademicYearId { get; set; }
        [Required]
        public DateTime ExamStartDate { get; set; }= DateTime.Now;
        [Required]
        public DateTime ExamEndDate { get; set; } = DateTime.MinValue;
        public bool IsPublished { get; set; }
        public List<SelectListItem> Classes { get; set; }
        public List<SelectListItem> AcademicYears { get; set; }
    }
}
