using System;
using System.ComponentModel.DataAnnotations;

namespace eSchoolSystem.Areas.Admin.Models
{
    public class AdmissionModel
    {
        public int iAdmissionId { get; set; }
        public int tStudentId { get; set; }
        public string RegNo { get; set; }
        public string StudentName { get; set; }

        [Required(ErrorMessage = "Please Select Class Level")]
        public int tClassId { get; set; }
        public string ClsLevel { get; set; }
        [Required(ErrorMessage = "Please Select Section")]
        public int tSectionId { get; set; }
        public string Section { get; set; }
        [Required(ErrorMessage = "Please Enter GR Number")]
        public string GR_Number { get; set; }
        [Required(ErrorMessage = "Please Enter Receipt Number")]
        public string Adm_Rcpt_No { get; set; }
        [Required(ErrorMessage = "Please Enter Admission Remarks")]
        public string Adm_Remarks { get; set; }
        [Required(ErrorMessage = "Please Select Admission Date")]
        public DateTime Adm_Date { get; set; }
        [Required(ErrorMessage = "Please Enter Fees")]
        public decimal MonthlyFee { get; set; }
        public bool isApproved { get; set; }
        public byte CurrentStatus { get; set; }
        public string FinalRemark { get; set; }
    }
}
