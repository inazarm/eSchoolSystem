using eSchoolSystem.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace eSchoolSystem.Areas.Admin.Models
{
    public class StudentViewModel
    {
        public Student std { get; set; }
        public StudentModel stdInfo { get; set; }
        public StudentModel GuardianModel { get; set; }
        public Guardian stdGuardian { get; set; }
    }
}
