using System.ComponentModel.DataAnnotations;

namespace eSchoolSystem.Data
{
    public class StdStatus
    {
        [Key]
        public int iStatusId { get; set; }
        public int StatusId { get; set; }
        public string StatusName { get; set; }
        public string StatusDesc { get; set; }
    }
}
