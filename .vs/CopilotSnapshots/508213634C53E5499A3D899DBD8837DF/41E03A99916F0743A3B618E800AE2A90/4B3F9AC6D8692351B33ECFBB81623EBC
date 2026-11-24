using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace eSchoolSystem.Data
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }
        public string StudentNo { get; set; }
        public string PhotoUrl { get; set; }        
        public string FullName { get; set; }
        public DateTime? DOB { get; set; }
        public Int16? Age { get; set; }
        public string Gender { get; set; }
        public string Religion { get; set; }
        public string Caste { get; set; }
        public string PlaceOfBirth { get; set; }
        public int CountryId { get; set; }
        public string CountryName { get; set; }
        public string CurrentAddress { get; set; }
        public string PermanentAddress { get; set; }
        public string ContactNo1 { get; set; }
        public string ContactNo2 { get; set; }
        public string Email { get; set; }
        public string WhatsApp { get; set; }
        public string MedicalIssue { get; set; }
        public string BloodGroup { get; set; }
        public string LastSchool { get; set; }
        public string LastClass { get; set; }
        public string LastSchoolYear { get; set; }
        public string LastClassGrade { get; set; }
        public string LastClassPercentage { get; set; }
  
        public int StatusID { get; set; }
        public string StatusName { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? ModifiedDate { get; set; }

        public int CreatedBy { get; set; }
        public int? ModifiedBy { get; set;}
        public DateTime? DeletedDate { get; set; }
        public int? DeletedBy { get; set; }
        public int tGuardianId { get; set; }
        public Guardian guardian { get; set; }
        public Admission Admission { get; set; }
        public ICollection<Promotion> Promotions { get; set; }
    }
}
