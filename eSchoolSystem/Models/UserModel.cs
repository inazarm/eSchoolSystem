using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace eSchoolSystem.Models
{
    public class UserModel
    {
        [Required(ErrorMessage = "User Name is required field!")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Password is required field!")]
        [DataType(DataType.Password)]
        public string UserPassword { get; set; }
    }
}
