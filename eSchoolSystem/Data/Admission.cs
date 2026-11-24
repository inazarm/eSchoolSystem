using System;
using System.ComponentModel.DataAnnotations;

namespace eSchoolSystem.Data
{
    public class Admission
    {
        [Key]
        public int AdmissionId { get; set; }
        public int StudentId { get; set; }
        public int ClassId { get; set; }
        public int SectionId { get; set; }
        public string GRNumber { get; set; }
        public string ReceiptNo { get; set; }
        public string Remarks { get; set; }
        public  DateTime AdmissionDate { get; set; }
        public decimal MonthlyFee { get; set; }
        public bool IsApproved { get; set; }
        public byte CurrentStatus { get; set; }
        public string FinalRemark { get; set; }
        public DateTime CreatedDate { get; set; }= DateTime.Now;
        public DateTime? ModifiedDate { get; set; }

        public int CreateBy { get; set; }
        public int? ModifiedBy { get; set; }
        public string Ip_Address { get; set; }
        public Student Student { get; set; }
    }
}
