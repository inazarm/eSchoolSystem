using eSchoolSystem.CustomValidation;
using eSchoolSystem.Data;
using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace eSchoolSystem.Areas.Admin.Models
{
    public class StudentModel
    {
        public int StudentId { get; set; }
        public string PhotoUrl { get; set; }
        [NotMapped]

        [MaxFileSize(1*1024 * 1024)]
        [AllowedExtensions(new string[] { ".jpg", ".png" })]
        public IFormFile ImageFile { get; set; }

        public string GRNo { get; set; }

        [Required(ErrorMessage = "required field")]
        public string FullName { get; set; }
        
        public DateTime? DOB { get; set; }

        public Int16? Age { get; set; }
        [Required(ErrorMessage = "required field")]
        public string Gender { get; set; }
        public string Religion { get; set; }
        public string Caste { get; set; }
        public string PlaceOfBirth { get; set; }
        public int CountryId { get; set; }
        public string CountryName { get; set; }
        [Required(ErrorMessage = "can not be empty")]
        public string CurrentAddress { get; set; }
        [Required(ErrorMessage = "can not be empty")]
        public string PermanentAddress { get; set; }
        [Required(ErrorMessage = "required field")]
        public string SContactNo1 { get; set; }
        public string SContactNo2 { get; set; }        
        [EmailAddress]
        public string SEmail { get; set; }
        public string SWhatsApp { get; set; }
        public string MedicalIssue { get; set; }
        public string BloodGroup { get; set; }
        public string Last_School { get; set; }
        public string Last_Class { get; set; }
        public string Last_SchoolYear { get; set; }
        public string Last_ClassGrade { get; set; }
        public string Last_ClassPercentage { get; set; }
        public int StatusID { get; set; }
        public string StatusName { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public bool familyInfoExist { get; set; }
        public int GuardianId { get; set; }
        public int iGuardianId { get; set; }
        [Required(ErrorMessage ="Required field")]
        public string GuardianName { get; set; }
        public string RelationWithStudent { get; set; }
        [Required(ErrorMessage = "Required field")]
        public string FContactNo { get; set; }
        [Required(ErrorMessage = "Required")]
        public string CNICNo { get; set; }
        public string FEmail { get; set; }
        public string FWhatsApp { get; set; }
        public string Qualification { get; set; }
        public string MotherQualifiction { get; set; }
        public string Occupation { get; set; }
        public string MotherOccupation { get; set; }
        public string OfficeAddress { get; set; }
        public string OfficeContact { get; set; }

        [Required(ErrorMessage = "Please Select Class Level")]
        public int tClassId { get; set; }
        public string ClsLevel { get; set; }
        [Required(ErrorMessage = "Please Select Section")]
        public int tSectionId { get; set; }
        public string Section { get; set; }
        //[Required(ErrorMessage = "Please Enter GR Number")]
        public string GR_Number { get; set; }
        [Required(ErrorMessage = "Please Enter Receipt Number")]
        public string Adm_Rcpt_No { get; set; }
        public string Adm_Remarks { get; set; }
        [Required(ErrorMessage = "Please Select Admission Date")]
        public DateTime Adm_Date { get; set; }
        [Required(ErrorMessage = "Please Enter Fees")]
        public decimal MonthlyFee { get; set; }
        public string FinalRemark { get; set; }
        public string StudentNo { get; set; }
        public string ClassName { get; set; }
        public string SectionName { get; set; }
    }
}
