using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace eSchoolSystem.Areas.Admin.Models
{
    public class GuardianModel
    {
        public int iGuardianId { get; set; }
        public string GuardianName { get; set; }
        public string RelationWithStudent { get; set; }
        public string ContactNo { get; set; }
        public string CNICNo { get; set; }
        public string Email { get; set; }
        public string WhatsApp { get; set; }
        public string Qualification { get; set; }
        public string MotherQualifiction { get; set; }
        public string Occupation { get; set; }
        public string MotherOccupation { get; set; }
        public string OfficeAddress { get; set; }
        public string OfficeContact { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
        public int CreatedBy { get; set; }
        public int ModifiedBy { get; set; }
    }
}
