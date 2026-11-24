using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.VisualBasic;
using System;
using System.ComponentModel.DataAnnotations;

namespace eSchoolSystem.Data
{
    public class AttendanceStatus
    {
        [Key]
        public int AttendanceStatusId { get; set; }
        [Required]
        [MaxLength(50)]
        public string FullName { get; set; }
        [MaxLength(1)]
        public char ShortName { get; set; }
        [MaxLength(100)]
        public string Description { get; set; }
        public bool IsActive   { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;

    }
}
