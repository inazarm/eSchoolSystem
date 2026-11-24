using System.ComponentModel.DataAnnotations;
using System;

namespace eSchoolSystem.Areas.Admin.Models
{
    public class CourseModel
    {
        public int iCourseId { get; set; }
        [Required(ErrorMessage = "Course Code field is required.")]
        public string courseCode { get; set; }
        [Required(ErrorMessage = "Course Name field is required.")]
        public string courseName { get; set; }
		[Required(ErrorMessage = "Destription field is required.")]
		public string courseDecscription { get; set; }
        public bool courseStatus { get; set; }
        public bool isDeleted { get; set; }
    }
}
