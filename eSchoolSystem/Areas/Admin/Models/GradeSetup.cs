using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace eSchoolSystem.Areas.Admin.Models
{
    [Table("tbl_GradeSetup")]
    public class GradeSetup
    {
        [Key]
        public int GradeSetupId { get; set; }
        [Required]
        [StringLength(10)]
        public string GradeName { get; set; }
        public decimal MinPercentage { get; set; }
        public decimal MaxPercentage { get; set; }
        public bool IsPass { get; set; }
        public decimal? GradePoint { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
