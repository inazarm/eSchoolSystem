namespace eSchoolSystem.Areas.Admin.Models
{
    public class DashboardViewModel
    {
        public int ActiveStudents { get; set; }
        public int ActiveTeachers { get; set; }
        public int ActiveClasses { get; set; }
        public int AdmissionsThisMonth { get; set; }
        public decimal FeesCollectedThisMonth { get; set; }
        public decimal OutstandingFees { get; set; }
        public string CurrentMonth { get; set; } = string.Empty;
    }
}
