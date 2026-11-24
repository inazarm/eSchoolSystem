using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace eSchoolSystem.Data
{
    public class Promotion
    {
        [Key]
        public int PromotionId { get; set; }
        [Required]
        public int StudentId { get; set; }
        [Required]
        public int AcademicYearId { get; set; }
        [Required]
        public int ClassId { get; set; }
        [Required]
        public int SectionId { get; set; }
        public int AdmissionId { get; set; }    // ✅ Traceability
        public int RollNo { get; set; }
       
        public DateTime EnrollmentDate { get; set; } = DateTime.Now;
        public DateTime? PromotionDate { get; set; }
        public string EnrollmentRemark { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? ModifiedDate { get; set; }
        public int CreatedBy { get; set; }
        public int? ModifiedBy { get; set; }
        public string IpAddress { get; set; }
        public DateTime? ExitDate { get; set; }
        public string ExitReason { get; set; }
        public int? ExitTypeId { get; set; }
        public bool IsPromoted { get; set; } = false;
        // Navigation Properties
        [ForeignKey("StudentId")]
        public Student Student { get; set; }

        [ForeignKey("AcademicYearId")]
        public AcademicYear AcademicYear { get; set; }

        [ForeignKey("ClassId")]
        public ClassLevel ClassLevel { get; set; }

        [ForeignKey("SectionId")]
        public Section Section { get; set; }

        public Admission Admission { get; set; }

    }
}
