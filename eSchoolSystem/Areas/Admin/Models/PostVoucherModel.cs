using System;
using System.ComponentModel.DataAnnotations;

namespace eSchoolSystem.Areas.Admin.Models
{
    public class PostVoucherModel
    {
        public int iFeePaymentId { get; set; }
        public int tVoucherId { get; set; }
        public int tStudentId { get; set; }
        public int tClassId { get; set; }
        public string ClassLevel { get; set; }
        public string StudentName { get; set; }
        public string FatherName { get; set; }
        public string GRNo { get; set; }
        public decimal TotalFee { get; set; }
        public decimal GrandTotal { get; set; }
        public DateTime FeeMonth { get; set; }
        [DataType(DataType.Date)]
        public DateTime DueDate { get; set; }
        [Required]
        [DataType(DataType.Date)]
        public Nullable<DateTime> PaymentDate { get; set; }
        [Required]
        public Nullable<decimal> PaymentReceived { get; set; }
        public Nullable<decimal> Arrears { get; set; }
        public string PaymentRemarks { get; set; }
        public bool Status { get; set; }
    }
}
