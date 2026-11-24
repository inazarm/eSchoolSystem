using System;
using System.Collections.Generic;

namespace eSchoolSystem.Areas.Admin.Models
{
    public class AttendanceMarkModel
    {
        public int ClassId { get; set; }
        public DateTime AttendanceDate { get; set; }
        public List<AttendanceStudentModel> Students { get; set; }
    }
}
