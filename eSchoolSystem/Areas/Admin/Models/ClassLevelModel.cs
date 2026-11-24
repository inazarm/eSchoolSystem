using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace eSchoolSystem.Areas.Admin.Models
{
    public class ClassLevelModel
    {
        public int tclsId { get; set; }

        [Required(ErrorMessage ="required")]
        public int clsNo { get; set; }
        [Required(ErrorMessage = "required")]
        public string clsName { get; set; }
        [Required(ErrorMessage = "required")]
        public string clsDesc { get; set; }
        public bool tclsStatus { get; set; }
    }
}
