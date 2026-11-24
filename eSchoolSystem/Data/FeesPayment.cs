using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace eSchoolSystem.Data
{
    public class FeesPayment
    {
        [Key]
        public int FeePaymentId { get; set; }
        public int VoucherId { get; set; }
        public int StudentId { get; set; }        
        public int EnrollmentId { get; set; }        
        public DateTime PaymentDate { get; set; }
        public decimal PaymentReceived { get; set; }
        public decimal Arrears { get; set; }
        public decimal CaryForword { get; set; }
        public string PaymentRemarks { get; set; }
        public Nullable<DateTime> CreatedOn { get; set; }
        public Nullable<DateTime> ModifiedOn { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public bool Status { get; set; }

        [ForeignKey("tVoucherId")]
        public virtual FeeVoucher feeVoucher { get; set; }
    }
}
