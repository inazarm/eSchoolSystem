using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace eSchoolSystem.Data
{
    public class Course
    {
        [Key]
        public int CourseId { get; set; }
        public string CourseCode { get; set; }
        public string CourseName { get; set; }
        public string CourseDecscription { get; set; }
        public bool CourseStatus { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public DateTime? ModifiedOn { get; set; }
        public int CreatedBy { get; set; }
        public int? ModifiedBy { get; set; }
        public string SystemIp { get; set; }

        public List<CoursesClass> ClassCourse { get; set; }
    }
}
