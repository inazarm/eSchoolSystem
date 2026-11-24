namespace eSchoolSystem.Areas.Admin.Models
{
    public class StudentBulkMarkEntry
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public decimal TotalMarks { get; set; } = 100;
        public decimal MarksObtained { get; set; }
    }
}
