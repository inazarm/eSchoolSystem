namespace eSchoolSystem.Areas.Admin.Models
{
    public class StudentResultSummaryVM
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public string ClassName { get; set; }
        public string SectionName { get; set; }

        public decimal TotalObtained { get; set; }
        public decimal TotalMarks { get; set; }
        public decimal Percentage { get; set; }
        public string Grade { get; set; }
    }
}
