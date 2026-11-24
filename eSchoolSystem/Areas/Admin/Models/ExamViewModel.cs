using System.ComponentModel.DataAnnotations;

namespace eSchoolSystem.Areas.Admin.Models
{
    public class ExamViewModel
    {
        public int ExamId { get; set; }

        [Required(ErrorMessage = "Exam name is required.")]
        [StringLength(100)]
        public string ExamName { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
