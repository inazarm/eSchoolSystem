using System;

namespace eSchoolSystem.Areas.Admin.Models
{
    public class PromotionModel
    {
        // Keys
        public int AdmissionId { get; set; }
        public int StudentId { get; set; }

        // Student Info
        public string StudentName { get; set; }
        public string StudentNo { get; set; }

        // Current Class Info
        public int CurrentClassId { get; set; }
        public string CurrentClassName { get; set; }

        public int CurrentSectionId { get; set; }
        public string CurrentSectionName { get; set; }

        // New Promotion Info
        public int NewClassId { get; set; }
        public int NewSectionId { get; set; }

        // Academic Year
        public int AcademicYearId { get; set; }
        public string AcademicYearName { get; set; }

        // Promotion Details
        public DateTime PromotionDate { get; set; } = DateTime.Today;

        public string Remarks { get; set; }

        public bool IsApproved { get; set; }

        public decimal MonthlyFee { get; set; }

        public string GRNumber { get; set; }

        public string ReceiptNo { get; set; }

        public int RollNo { get; set; }
    }
}
