using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace eSchoolSystem.Areas.Admin.Models
{
    [Table("tbl_ResultPublish")]
    public class ResultPublish
    {
        [Key]
        public int ResultPublishId { get; set; }
        public int AcademicYearId { get; set; }
        public int? ClassId { get; set; }
        public int ExamId { get; set; }
        public bool IsPublished { get; set; }
        public DateTime? PublishedOn { get; set; }
        public int? PublishedBy { get; set; }
        public bool IsLocked { get; set; }
        public DateTime CreatedOn { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public int? ModifiedBy { get; set; }
    }
}
