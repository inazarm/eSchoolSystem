using eSchoolSystem.Data;
using System.ComponentModel.DataAnnotations;

namespace eSchoolSystem.Areas.Admin.Models
{
    public class CourseClassAssignModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please Select Course Name")]
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public string CourseCode { get; set; }
        public Course Course { get; set; }

        [Required(ErrorMessage = "Please Select Class level")]
        public int ClassId { get; set; }
        public string ClassName { get; set; }
        public ClassLevel Class { get; set; }

        public bool Status { get; set; }
    }
}
