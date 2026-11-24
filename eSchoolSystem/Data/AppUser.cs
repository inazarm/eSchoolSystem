using System;
using System.ComponentModel.DataAnnotations;

namespace eSchoolSystem.Data
{
    public class AppUser
    {
        [Key]
        public int Id { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public bool IsActive { get; set; } = true;
        public int StatusId { get; set; }
        public string Status { get; set; }
        public int RoleId { get; set; }
        public AppRole Role { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }= DateTime.Now;
        public int? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
    }
}
