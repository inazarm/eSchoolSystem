using System;
using System.ComponentModel.DataAnnotations;
namespace eSchoolSystem.Areas.Admin.Models
{
    public class FeeVoucherModel
    {
        public int iVoucherId { get; set; }
        [Required(ErrorMessage = "Please Select Class")]
        public int tClassId { get; set; }
        [Required(ErrorMessage = "Please Select Student")]
        public int tStudentId { get; set; }
        public string StudentName { get; set; }
        public string FatherName { get; set; }
        public string GRNo { get; set; }
        public string ClassLevel { get; set; }
        //[Required(ErrorMessage = "Please Enter Admission Fee")]
        public Nullable<decimal> AdmissionFee { get; set; }

        //[Required(ErrorMessage = "Please Enter Annual Fee")]
        public Nullable<decimal> AnnualFee { get; set; }

        //[Required(ErrorMessage = "Please Enter Admission Test/Form Fee")]
        public Nullable<decimal> AdmissionTestFee { get; set; }

        public decimal MonthlyFee { get; set; }

        //[Required(ErrorMessage = "Please Enter Discount")]
        public byte? Discount { get; set; }

        //[Required(ErrorMessage = "Please Enter Arrears Fee")]
        public Nullable<decimal> ArrearsFee { get; set; }

        //[Required(ErrorMessage = "Please Enter Penalty Fee")]
        public Nullable<decimal> PenaltyFee { get; set; }

        //[Required(ErrorMessage = "Please Enter Exam Fee")]
        public Nullable<decimal> ExamFee { get; set; }

        //[Required(ErrorMessage = "Please Enter Book/Stationary Charges")]
        public Nullable<decimal> BookStationary { get; set; }
        
        //[Required(ErrorMessage = "Please Enter Other Fee")]
        public Nullable<decimal> OtherCharges { get; set; }

        //[Required(ErrorMessage = "Please Enter Total Fee")]
        public decimal TotalFee { get; set; }

        public decimal LateFee { get; set; }

        public decimal GrandTotal { get; set; }

        [Required(ErrorMessage = "Please Select Fees Month")]
        [DisplayFormat(DataFormatString = "{0:MMM-yyyy}")]
        public DateTime FeeMonth { get; set; }
       
        [Required(ErrorMessage = "Please Select Due Date")]
        public DateTime DueDate { get; set; }
        public int FeeType { get; set; }
        public string FeeTypeName { get; set; }
        public bool IsPaid { get; set; }
    }
}
