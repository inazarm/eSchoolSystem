using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace eSchoolSystem.Data
{
    public class ClassLevel
    {
        [Key]
        public int ClassId { get; set; }
        public int ClassNo { get; set; }
        public string ClassName { get; set; }
        public string ClassDesc { get; set; }
        public bool ClassStatus { get; set; } = true;
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public string SystemIp { get; set; }

        public List<CoursesClass> ClassCourse { get; set; }
    }
}
