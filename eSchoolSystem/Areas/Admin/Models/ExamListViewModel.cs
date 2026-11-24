using System;

namespace eSchoolSystem.Areas.Admin.Models
{
    public class ExamListViewModel
    {
        public int ExamId { get; set; }
        public string ExamName { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; }
    
    }
}
