using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace eSchoolSystem.Areas.Admin.Models
{
    public class ClassSectionModel
    {
        public int iSectionId { get; set; }
        [Required]
        public int SectionNo { get; set; }
        [Required]
        public string SectionName { get; set; }
        [Required]
        public string SectionDesc { get; set; }
        public bool SectionStatus { get; set; }
    }
}
