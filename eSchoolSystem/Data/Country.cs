using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace eSchoolSystem.Data
{
    public class Country
    {
        [Key]
        public int iCountryId { get; set; }
        public string CountryName { get; set; }
        public string Description { get; set; }
        public DateTime CreatedDate { get; set; }

        public DateTime ModifiedDate { get; set; }
        public bool isActive { get; set; }
    }
}
