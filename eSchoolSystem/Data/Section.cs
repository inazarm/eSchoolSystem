using System;
using System.ComponentModel.DataAnnotations;


namespace eSchoolSystem.Data
{
    public class Section
    {
        [Key]
        public int iSectionId { get; set; }
        public int SectionNo { get; set; }
        public string SectionName { get; set; }

        public string SectionDesc { get; set; }

        public bool SectionStatus { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }

        public Nullable<DateTime> ModifiedDate { get; set; }
        public int ModifiedBy { get; set; }

    }
}
