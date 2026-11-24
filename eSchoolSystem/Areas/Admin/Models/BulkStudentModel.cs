using System.Collections.Generic;

namespace eSchoolSystem.Areas.Admin.Models
{
    public class BulkStudentModel
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public List<StudentBulkMarkModel> Marks { get; set; } = new List<StudentBulkMarkModel>();
    }
}
