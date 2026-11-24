using System;
using System.ComponentModel.DataAnnotations;

namespace eSchoolSystem.Data
{
    public class CoursesClass
    {
        [Key]
        public int ClassCourseId { get; set; }        
        public int ClassId { get; set; }
        public int CourseId { get; set; }
        public bool Status { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
        public DateTime CreatedOn { get; set; }= DateTime.Now;
        public int CreatedBy { get; set; }
        public Course Course { get; set; }
        public ClassLevel ClassLevel { get; set; }
    }
}
