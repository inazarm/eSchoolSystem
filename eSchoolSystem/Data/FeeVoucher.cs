using System;
using System.ComponentModel.DataAnnotations;

namespace eSchoolSystem.Data
{
    public class FeeVoucher
    {
        [Key]
        public int VoucherId { get; set; }
        public int StudentId { get; set; }
        public int EntrollmentId { get; set; }
        public string StudentName { get; set; }
        public string GRNo { get; set; }
        public decimal Admission { get; set; }
        public decimal Annual { get; set; }
        public decimal AdmissionTest { get; set; }
        public decimal Monthly { get; set; }
        public Byte Discount { get; set; }
        public decimal Arrears { get; set; }
        public decimal Penalty { get; set; }
        public decimal Exam { get; set; }
        public decimal BookStationary { get; set; }
        public decimal Other { get; set; }
        public decimal Total { get; set; }
        public decimal LateFee{ get; set; }
        public decimal GrandTotal { get; set; }
        public DateTime DueDate { get; set; }
        [Required(ErrorMessage ="Enter Monthly Fee")]
        public DateTime FeesMonth { get; set; }
        public int FeeType { get; set; }
        public bool IsPaid { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime ModifiedOn { get; set; }
        public int CreatedBy { get; set; }
        public int ModifiedBy { get; set; }
        public string SystemIP { get; set; }
        public string Status { get; set; }
        public string Remarks { get; set; }

        public virtual FeesPayment FeesPayment { get; set; }
    }
}
